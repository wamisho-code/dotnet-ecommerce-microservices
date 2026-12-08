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
        var checkUserExist = await _userRepository.CheckUserExistAsync(request.Email);
        if (!checkUserExist)
            throw UserException.EmailAlreadyTaken();
        var user = UserObjectMappings.ToUser(request);
        await  _userRepository.AddUserAsync(user, cancellationToken);
    }
}