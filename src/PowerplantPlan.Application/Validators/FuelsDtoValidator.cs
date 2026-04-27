using FluentValidation;
using PowerplantPlan.Application.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace PowerplantPlan.Application.Validators
{
    public sealed class FuelsDtoValidator : AbstractValidator<FuelsDto> 
    {
        public FuelsDtoValidator() { 
        RuleFor(x => x.GasInEuroPerMwh)
            .GreaterThanOrEqualTo(0).WithMessage("Gas cost must be greater than or equal to 0.");
        RuleFor(x => x.KerosineInEuroPerMwh)
            .GreaterThanOrEqualTo(0).WithMessage("Kerosine cost must be greater than or equal to 0.");
        RuleFor(x => x.Co2InEuroPerTon)
            .GreaterThanOrEqualTo(0).WithMessage("CO2 cost must be greater than or equal to 0.");
        RuleFor(x => x.WindInPercent)
            .InclusiveBetween(0, 100).WithMessage("Wind percentage must be between 0 and 100.");

            
        }

    }
}
