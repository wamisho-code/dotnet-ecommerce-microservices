using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrderService.Application.Command;
using OrderService.Domain.OrderException;
using OrderService.Utility;

namespace OrderService.Presentation;
[ApiController]
[Route("api/orders")]
[Authorize]
public class OrderController:ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<OrderController> _logger;

    public OrderController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<ActionResult> CreateOrder(CreateOrderDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var buyerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var command = OrderObjectMappings.ToCreateOrderCommand(dto,buyerId);
            var result= await _mediator.Send(command, cancellationToken);
            return StatusCode(StatusCodes.Status200OK, result);
        }
        catch (OrderException oe)
        {
            if (oe.StatusCode >= 500)
            {
                _logger.LogError(oe,oe.Message);
                return StatusCode(oe.StatusCode, "Something went wrong");
            }
            return StatusCode(oe.StatusCode, oe.Message);
        }
        catch (Exception e)
        {
            _logger.LogError(e,e.Message);
            return StatusCode(StatusCodes.Status500InternalServerError, e.Message);
        }
    }
}