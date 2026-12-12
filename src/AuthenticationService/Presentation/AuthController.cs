using AuthenticationService.Application.Dto;
using AuthenticationService.Application.Validation;
using AuthenticationService.Domain;
using AuthenticationService.Utilitty;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AuthenticationService.Presentation;
[ApiController]
[Route("api/auth")]
public class AuthController:ControllerBase
{
   
    private readonly IMediator _mediator;
    private readonly IValidator<RegisterDto> _validator;

    public AuthController(IMediator mediator,IValidator<RegisterDto> validator)
    {
        _mediator = mediator;
        _validator = validator;
    }

    [HttpPost("register")]
    public async Task<ActionResult> Register(RegisterDto dto)
    {
        var validatedDto = await _validator.ValidateAsync(dto);
        if (!validatedDto.IsValid)
            throw new AuthenticationException(
                StatusCodes.Status400BadRequest,
                validatedDto.ToDictionary().ErrorToString()
                );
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