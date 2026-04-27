using PowerplantPlan.Application.Interfaces;
using PowerplantPlan.Domain.Enums;
using PowerplantPlan.Domain.Exceptions;
using PowerplantPlan.Domain.Models;

namespace PowerplantPlan.Application.Services;

public class ProductionPlanService : IProductionPlanService
{
    public IList<ProductionPlanAllocation> ComputePowerPLanProduction(ProductionPlanRequest request)
    {
        if (request == null) return new List<ProductionPlanAllocation>();

        var sortedPowerplants = SortPowerPlantByMeritOrder(request.Powerplants, request.Fuels);
        var results = new List<ProductionPlanAllocation>();
        double remainingLoad = request.Load;

        foreach (var powerplant in sortedPowerplants)
        {
            // 1. Calculate real Pmax
            double realPmax = powerplant.Type == PowerplantType.Windturbine
                ? Math.Round(powerplant.Pmax * (request.Fuels.WindInPercent / 100.0), 1)
                : powerplant.Pmax;

            double p = 0;

            if (remainingLoad > 0)
            {
                p = Math.Min(remainingLoad, realPmax);

                // 2. Pmin constraint
                if (p > 0 && p < powerplant.Pmin)
                {
                    double excess = powerplant.Pmin - p;

                    // Attempt to reduce power from already allocated plants to compensate for this Pmin
                    if (CanCompensateExcess(results, sortedPowerplants, excess))
                    {
                        p = powerplant.Pmin;
                    }
                    else
                    {
                        // If we can't compensate, this plant can't be used effectively
                        p = 0;
                    }
                }

                remainingLoad -= p;
            }

            results.Add(new ProductionPlanAllocation { Name = powerplant.Name, Power = Math.Round(p, 1) });
        }

        // 3. Final capacity check
        if (Math.Abs(remainingLoad) > 0.1)
        {
            throw new InsufficientCapacityException(request.Load, request.Load - remainingLoad);
        }

        return results;
    }

    private bool CanCompensateExcess(List<ProductionPlanAllocation> results, List<Powerplant> allPowerplants, double excess)
    {
        foreach (var allocation in results.Where(a => a.Power > 0).Reverse())
        {
            var plant = allPowerplants.First(p => p.Name == allocation.Name);

            // Reduce until Pmin is reached
            double reducibleAmount = allocation.Power - plant.Pmin;

            if (reducibleAmount <= 0) continue;

            double reduction = Math.Min(excess, reducibleAmount);
            allocation.Power = Math.Round(allocation.Power - reduction, 1);
            excess -= reduction;

            if (excess <= 0.01) return true;
        }
        return false;
    }

    public List<Powerplant> SortPowerPlantByMeritOrder(List<Powerplant> powerplants, Fuels fuels)
    {
        return powerplants.OrderBy(p => CalcCostForPowerPlantByFuelType(p, fuels)).ToList();
    }

    public double CalcCostForPowerPlantByFuelType(Powerplant powerplant, Fuels fuels)
    {
        return powerplant.Type switch
        {
            // CO2 cost: 0.3 ton/MWh * price/ton
            PowerplantType.GasFired => (fuels.GasInEuroPerMwh + (0.3 * fuels.Co2InEuroPerTon)) / powerplant.Efficiency,
            PowerplantType.Turbojet => fuels.KerosineInEuroPerMwh / powerplant.Efficiency,
            PowerplantType.Windturbine => 0,
            _ => throw new ArgumentException("Unknown powerplant type")
        };
    }
}
