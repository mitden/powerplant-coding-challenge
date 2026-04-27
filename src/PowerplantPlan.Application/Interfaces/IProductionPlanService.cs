using PowerplantPlan.Domain.Models;

namespace PowerplantPlan.Application.Interfaces;

public interface IProductionPlanService
    {
        IList<ProductionPlanAllocation> ComputePowerPLanProduction(ProductionPlanRequest request);
    }