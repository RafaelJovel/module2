using FluentValidation;
using ConfigService.Api.Models.DTOs;

namespace ConfigService.Api.Validators;

public class UpdateConfigurationRequestValidator : AbstractValidator<UpdateConfigurationRequest>
{
    public UpdateConfigurationRequestValidator()
    {
        RuleFor(x => x.Config)
            .NotNull().WithMessage("Config is required")
            .NotEmpty().WithMessage("Config must contain at least one key-value pair");
    }
}
