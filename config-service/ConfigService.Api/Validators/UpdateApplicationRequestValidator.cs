using FluentValidation;
using ConfigService.Api.Models.DTOs;

namespace ConfigService.Api.Validators;

public class UpdateApplicationRequestValidator : AbstractValidator<UpdateApplicationRequest>
{
    public UpdateApplicationRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(255).WithMessage("Name must not exceed 255 characters");

        RuleFor(x => x.Comments)
            .MaximumLength(4000).WithMessage("Comments must not exceed 4000 characters")
            .When(x => !string.IsNullOrEmpty(x.Comments));
    }
}
