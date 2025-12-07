using FluentValidation;
using ConfigService.Api.Models.DTOs;

namespace ConfigService.Api.Validators;

public class CreateConfigurationRequestValidator : AbstractValidator<CreateConfigurationRequest>
{
    public CreateConfigurationRequestValidator()
    {
        RuleFor(x => x.ApplicationId)
            .NotEmpty().WithMessage("ApplicationId is required")
            .Length(26).WithMessage("ApplicationId must be a valid ULID (26 characters)");

        RuleFor(x => x.Config)
            .NotNull().WithMessage("Config is required")
            .NotEmpty().WithMessage("Config must contain at least one key-value pair");
    }
}
