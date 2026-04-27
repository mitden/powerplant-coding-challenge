using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using PowerplantPlan.Application.Dtos;
using PowerplantPlan.Application.Interfaces;
using PowerplantPlan.Application.mapper;
using PowerplantPlan.Domain.Models;
using System.ComponentModel.DataAnnotations;

namespace PowerplantPlan.Api.Controllers
{
    [ApiController]
    [Route("productionplan")]
    public class ProductionPlanController : ControllerBase
    {
        private readonly ILogger<ProductionPlanController> _logger;
        private readonly IProductionPlanService _ProductionPlanService;
        private readonly IValidator<ProductionPlanRequestDto> _validator;

        public ProductionPlanController(ILogger<ProductionPlanController> logger, IProductionPlanService productionPlanService, IValidator<ProductionPlanRequestDto> validator)
        {
            _logger = logger;
            _ProductionPlanService = productionPlanService;
            _validator = validator;

        }

        [HttpPost]
        public ActionResult<IList<ProductionPlanAllocationDto>> Post([FromBody] ProductionPlanRequestDto request)
        {
            _validator.ValidateAndThrow(request);
            var Result = _ProductionPlanService.ComputePowerPLanProduction(request.ToDomain());
            return Ok(Result.ToResponseList());
        }
    }
}
