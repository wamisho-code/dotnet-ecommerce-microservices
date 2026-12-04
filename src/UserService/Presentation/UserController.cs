using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserService.Application.Dto;
using UserService.Domain;
using UserService.Utility;

namespace UserService.Presentation;
[ApiController]
[Route("/api/user")]
[Authorize]
public class UserController:ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<UserController> _logger;
    public UserController(IMediator mediator,ILogger<UserController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpGet("profile/{id}")]
    public async Task<ActionResult<UserProfileResponseDto>> FetchUserProfile(Guid id)
    {
        try
        {
            if(id==Guid.Empty || id.ToString()=="")
                throw UserException.UserNotFound(Guid.Empty);
            var userId = (User.FindFirstValue(ClaimTypes.NameIdentifier));
            if (!userId.Equals(id.ToString()))
            {
                _logger.LogInformation($"ID1:{userId}\nId2:{id}");
                throw UserException.UserNotFound(id);
            }

            ;
            var query = UserObjectMappings.ToUserProfileQuery(id);
            var result= await _mediator.Send(query);
            return StatusCode(StatusCodes.Status200OK, result);
        }
        catch (UserException ue)
        {
            if (ue.StatusCode >= 500)
            {
                _logger.LogError(ue, ue.Message);
                return StatusCode(ue.StatusCode, "Something went wrong!");
            }

            return StatusCode(ue.StatusCode, ue.Message);
        }
        catch (Exception e)
        {
            _logger.LogError(e,e.Message);
            return StatusCode(StatusCodes.Status500InternalServerError, "Something went wrong!");
        }
    }
}