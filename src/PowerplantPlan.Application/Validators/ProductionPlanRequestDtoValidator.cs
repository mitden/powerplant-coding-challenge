using FluentValidation;
using PowerplantPlan.Application.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace PowerplantPlan.Application.Validators;

public sealed class ProductionPlanRequestDtoValidator : AbstractValidator<ProductionPlanRequestDto>
{
    public ProductionPlanRequestDtoValidator()
    {
        RuleFor(x => x.Load).NotEmpty()
            .GreaterThanOrEqualTo(0).WithMessage("Load must be greater than or equal to 0.");

        RuleFor(x => x.Fuels)
            .NotNull().WithMessage("Fuels information is required.")
            .SetValidator(new FuelsDtoValidator());
        RuleFor(x => x.Powerplants)
            .NotNull().WithMessage("Powerplants information is required.")
            .Must(p => p.Count > 0).WithMessage("At least one powerplant must be provided.")
            .ForEach(p => p.SetValidator(new PowerplantDtoValidator()));
     
    }
}
