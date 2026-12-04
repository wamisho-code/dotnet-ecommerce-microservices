namespace UserService.Domain;

public class User
{
    public Guid Id { get; private set; }
    public Guid AuthAccountId{get; private set; }
    public string FullName { get; private set; } = string.Empty;
    public string Email{get; private set; }= string.Empty;
    public string Phone{get; private set; }= string.Empty;

    public DateTime CreatedAt{get; private set; }
    public User(){}
    public static User Create(string fullName,Guid authAccountId,
        string email,string phone,DateTime createdAt)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw UserException.NameNotFound();
        if (string.IsNullOrWhiteSpace(email))
            throw UserException.EmailNotFound();
        if (string.IsNullOrWhiteSpace(phone))
            throw UserException.PhoneNotFound();
        if (authAccountId ==Guid.Empty)
            throw UserException.AuthIdNotFound();
        if (createdAt == null)
            throw UserException.CreatedAtNotFound();
        return new User
        {
            Id = Guid.NewGuid(),
            FullName = fullName,
            Email = email,
            Phone = phone,
            AuthAccountId = authAccountId,
            CreatedAt = createdAt
        };
    }
}