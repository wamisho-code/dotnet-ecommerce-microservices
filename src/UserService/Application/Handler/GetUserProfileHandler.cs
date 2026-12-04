using MediatR;
using UserService.Application.Dto;
using UserService.Application.Query;
using UserService.Application.Repository;
using UserService.Domain;
using UserService.Utility;

namespace UserService.Application.Handler;

public class GetUserProfileHandler:IRequestHandler<GetUserProfileQuery,UserProfileResponseDto>
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<GetUserProfileHandler> _logger;

    public GetUserProfileHandler(IUserRepository userRepository, ILogger<GetUserProfileHandler> logger)
    {
        _userRepository = userRepository;
        _logger = logger;
    }

    public async Task<UserProfileResponseDto> Handle(GetUserProfileQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var user = await _userRepository.UserExistsAsync(request.id, cancellationToken);
            if (user == null)
                throw UserException.UserNotFound(request.id);
            var profile = UserObjectMappings.ToUserProfileResponseDto(user);
            return profile;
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