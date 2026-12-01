namespace AuthenticationService.Domain;

public class AuthAccount
{
    public Guid Id { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public Role Role { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private AuthAccount() { } 

    public static AuthAccount Create(string email, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw AuthenticationException.EmailIsRequired();
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw AuthenticationException.PasswordIsRequired();

        return new AuthAccount
        {
            Id = Guid.NewGuid(),
            Email = email.Trim().ToLowerInvariant(),
            PasswordHash = passwordHash,
            Role = Role.USER,
            CreatedAt = DateTime.UtcNow
        };
    }
}