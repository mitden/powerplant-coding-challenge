using PowerplantPlan.Domain.Models;
using PowerplantPlan.Application.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace PowerplantPlan.Application.mapper;

public static class ProductionPlanMapper
{
    public static ProductionPlanRequest ToDomain(this ProductionPlanRequestDto requestDto)
    {
        var fuels = requestDto.Fuels.ToDomain();
        var powerplants = requestDto.Powerplants.Select(p => p.ToDomain()).ToList();

        return new ProductionPlanRequest(requestDto.Load, fuels, powerplants);
    }

    public static Powerplant ToDomain(this PowerplantDto powerplantDto)
    {
        return new Powerplant(powerplantDto.Name, powerplantDto.Type, powerplantDto.Efficiency, powerplantDto.Pmin, powerplantDto.Pmax);
    }

    public static Fuels ToDomain(this FuelsDto fuelsDto)
    {
        return new Fuels(fuelsDto.GasInEuroPerMwh, fuelsDto.KerosineInEuroPerMwh, fuelsDto.Co2InEuroPerTon, fuelsDto.WindInPercent);
    }

    public static ProductionPlanAllocationDto ToDto(this ProductionPlanAllocation allocation)
    {
        return new ProductionPlanAllocationDto { Name = allocation.Name, Power = allocation.Power };
    }

    public static IList<ProductionPlanAllocationDto> ToResponseList(this IEnumerable<ProductionPlanAllocation> allocations)
    {
        return allocations.Select(a => a.ToDto()).ToList();
    }
}