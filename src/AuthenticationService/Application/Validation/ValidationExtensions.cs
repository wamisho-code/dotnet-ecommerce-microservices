using FluentValidation;

namespace AuthenticationService.Application.Validation;

public static class ValidationExtensions
{
    public static string ErrorToString(this IDictionary<string, string[]> errors)
    {
        if (errors == null || errors.Count == 0)
            return string.Empty;
        return string.Join("; ", errors.Select(kvp =>
            $"{kvp.Key}: {string.Join(", ", kvp.Value)}"));
    }

    public static IRuleBuilderOptions<T, string> StrongPassword<T>(
        this IRuleBuilder<T, string> rule)
    {
        return rule
            .NotEmpty().WithMessage("Password must not be empty")
            .MinimumLength(8).WithMessage("Password must be more than 8 character")
            .Matches("[A-Z]").WithMessage("Password needs an uppercase letter.")
            .Matches("[0-9]").WithMessage("Password needs a number.");
    }
}