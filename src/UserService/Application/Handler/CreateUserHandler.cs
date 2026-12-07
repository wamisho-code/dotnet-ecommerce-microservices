using MediatR;
using UserService.Application.Command;
using UserService.Application.Repository;
using UserService.Domain;
using UserService.Utility;

namespace UserService.Application.Handler;

public class CreateUserHandler:IRequestHandler<CreateUserCommand>
{
    private readonly IUserRepository _userRepository;

    public CreateUserHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var user = UserObjectMappings.ToUser(request);
        await  _userRepository.AddUserAsync(user, cancellationToken);
    }
}