using AuthenticationService.Application.Dto;
using AuthenticationService.Domain;
using AuthenticationService.Utilitty;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AuthenticationService.Presentation;
[ApiController]
[Route("api/auth")]
public class AuthController:ControllerBase
{
    private readonly ILogger<AuthController> _logger;
    private readonly IMediator _mediator;

    public AuthController(ILogger<AuthController> logger, IMediator mediator)
    {
        _logger = logger;
        _mediator = mediator;
    }

    [HttpPost("register")]
    public async Task<ActionResult> Register(RegisterDto dto)
    {
        try
        {
            var command = AuthObjectMappings.ToRegisterCommand(dto);
            await _mediator.Send(command);
            return StatusCode(StatusCodes.Status200OK, "Registered Successfully");
        }
        catch (AuthenticationException ae)
        {
            if (ae.StatusCode >= 500)
            {
                _logger.LogError(ae, ae.Message);
                return StatusCode(ae.StatusCode, "Something went wrong!");
            }
            return StatusCode(ae.StatusCode, ae.Message);
        }
        catch (Exception e)
        {
            _logger.LogError(e,e.Message);
            return StatusCode(StatusCodes.Status500InternalServerError, "Something went wrong!");
        }
    }
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login(LoginRequestDto dto)
    {
        try
        {
            var command = AuthObjectMappings.ToLoginCommand(dto);
            var result=await _mediator.Send(command);
            return StatusCode(StatusCodes.Status200OK, result);
        }
        catch (AuthenticationException ae)
        {
            if (ae.StatusCode >= 500)
            {
                _logger.LogError(ae, ae.Message);
                return StatusCode(ae.StatusCode, "Something went wrong!");
            }
            return StatusCode(ae.StatusCode, ae.Message);
        }
        catch (Exception e)
        {
            _logger.LogError(e,e.Message);
            return StatusCode(StatusCodes.Status500InternalServerError, "Something went wrong!");
        }
    }
}