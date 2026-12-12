using AuthenticationService.Application.Dto;
using FluentValidation;

namespace AuthenticationService.Application.Validation;

public class RegisterRequestValidator:AbstractValidator<RegisterDto>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.FullName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("{PropertyName} must not be empty")
            .MinimumLength(3).WithMessage("Name must be more than 3 character")
            .MaximumLength(20).WithMessage("Name must be less than 20 character");
        RuleFor(x => x.Email)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Email must not be empty")
            .EmailAddress().WithMessage("Invalid email");
        RuleFor(x => x.Password)
            .Cascade(CascadeMode.Stop)
            .StrongPassword();
        RuleFor(x => x.Phone)
            .Cascade(CascadeMode.Stop)
            .NotEmpty().WithMessage("Phone number must not be empty")
            .Matches(@"^(?:\+251|0)[79]\d{8}$")
            .WithMessage("Enter valid ethiopian phone number");
    }

    
}