using System.ComponentModel.DataAnnotations;

namespace AuthenticationService.Application.Dto;

public record RegisterDto
{
    [Required(ErrorMessage = "Name is required")]
    [StringLength(50, MinimumLength = 2)]
    public string FullName { get; init; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress]
    public string Email { get; init; } = string.Empty;

    [Required(ErrorMessage = "Password is required")]
    [MinLength(8, ErrorMessage = "Password must be at least 8 characters")]
    public string Password { get; init; } = string.Empty;

    [Required(ErrorMessage = "Phone is required")]
    [Phone]
    public string Phone { get; init; } = string.Empty;
}