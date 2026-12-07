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
        var command = AuthObjectMappings.ToRegisterCommand(dto);
        await _mediator.Send(command);
        return StatusCode(StatusCodes.Status200OK, "Registered Successfully");
    }
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponseDto>> Login(LoginRequestDto dto)
    {
        var command = AuthObjectMappings.ToLoginCommand(dto);
        var result=await _mediator.Send(command);
        return StatusCode(StatusCodes.Status200OK, result);
    }
}