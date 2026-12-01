using MediatR;
using UserService.Application.Command;
using UserService.Application.Repository;
using UserService.Domain;

namespace UserService.Application.Handler;

public class DeleteAccountHandler:IRequestHandler<DeleteAccountCommand,bool>
{
    private readonly IUserRepository _userRepository;

    public DeleteAccountHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<bool> Handle(DeleteAccountCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var user = await _userRepository.UserExistsAsync(request.id, cancellationToken);
            if (user == null)
                throw UserException.UserNotFound(request.id);
            return await _userRepository.DeleteUserAsync(user, cancellationToken);
        }
        catch (UserException ue)
        {
            throw;
        }
        catch (Exception e)
        {
            throw UserException.SomethingWentWrong(e);
        }
    }
}