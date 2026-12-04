using Contracts.Events;
using UserService.Application.Command;
using UserService.Application.Dto;
using UserService.Application.Query;
using UserService.Domain;

namespace UserService.Utility;

public class UserObjectMappings
{
    public static User ToUser(CreateUserCommand command)
    {
        return User.Create(
            fullName: command.FullName,
            email: command.Email,
            phone: command.Phone,
            authAccountId: command.AuthAccountId,
            createdAt:command.CreatedAt
        );
    }

    public static CreateUserCommand ToCreateUserCommand(UserRegistered message) =>
        new CreateUserCommand(
            FullName: message.FullName,
            Email: message.Email,
            AuthAccountId: message.AccountId,
            Phone: message.Phone,
            CreatedAt: message.createdAt
        );

    public static UserProfileResponseDto ToUserProfileResponseDto(User user) =>
        new UserProfileResponseDto(
            FullName: user.FullName,
            Email: user.Email,
            Phone: user.Phone
        );

    public static GetUserProfileQuery ToUserProfileQuery(Guid id) =>
        new GetUserProfileQuery(id);
}