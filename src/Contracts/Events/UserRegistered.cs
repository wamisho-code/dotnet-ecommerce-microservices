namespace Contracts.Events;

public record UserRegistered(
    Guid AccountId,
    string FullName,
    string Email,
    string Phone,
    DateTime createdAt
    );