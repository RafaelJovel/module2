using FluentValidation.TestHelper;
using ConfigService.Api.Models.DTOs;
using ConfigService.Api.Validators;
using Xunit;

namespace ConfigService.Api.Tests.Validators;

public class CreateApplicationRequestValidatorTests
{
    private readonly CreateApplicationRequestValidator _validator;

    public CreateApplicationRequestValidatorTests()
    {
        _validator = new CreateApplicationRequestValidator();
    }

    [Fact]
    public void Should_Have_Error_When_Name_Is_Empty()
    {
        var request = new CreateApplicationRequest { Name = "" };
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public void Should_Have_Error_When_Name_Exceeds_MaxLength()
    {
        var request = new CreateApplicationRequest { Name = new string('a', 256) };
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public void Should_Have_Error_When_Comments_Exceeds_MaxLength()
    {
        var request = new CreateApplicationRequest 
        { 
            Name = "ValidName",
            Comments = new string('a', 4001)
        };
        var result = _validator.TestValidate(request);
        result.ShouldHaveValidationErrorFor(x => x.Comments);
    }

    [Fact]
    public void Should_Not_Have_Error_When_Request_Is_Valid()
    {
        var request = new CreateApplicationRequest 
        { 
            Name = "ValidApp",
            Comments = "Valid comments"
        };
        var result = _validator.TestValidate(request);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_Not_Have_Error_When_Comments_Is_Null()
    {
        var request = new CreateApplicationRequest 
        { 
            Name = "ValidApp",
            Comments = null
        };
        var result = _validator.TestValidate(request);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
