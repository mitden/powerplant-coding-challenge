using FluentValidation;
using PowerplantPlan.Application.Dtos;
using System;
using System.Collections.Generic;
using System.Text;

namespace PowerplantPlan.Application.Validators
{
    public sealed class PowerplantDtoValidator  : AbstractValidator<PowerplantDto>
    {
        public PowerplantDtoValidator() { 
        
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Powerplant name is required.")
            .MaximumLength(100).WithMessage("Powerplant name must not exceed 100 characters.");
            
            RuleFor(x => x.Type).NotNull().WithMessage("Powerplant type is required.");
            RuleFor(x => x.Efficiency)
            .InclusiveBetween(0.0, 1.0).WithMessage("Efficiency must be between 0 and 1."); 
        RuleFor(x => x.Pmin)
            .GreaterThanOrEqualTo(0).WithMessage("Pmin must be greater than or equal to 0.");       
        RuleFor(x => x.Pmax)
            .GreaterThanOrEqualTo(x => x.Pmin).WithMessage("Pmax must be greater than or equal to Pmin.");
        }
    }
}
