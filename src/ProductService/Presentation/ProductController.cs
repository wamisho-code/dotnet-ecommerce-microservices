using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductService.Application.Dto;
using ProductService.Domain.ProductException;
using ProductService.Presentation.HelperClasses;
using ProductService.Utility;

namespace ProductService.Presentation;
[ApiController]
[Route("/api/product")]
[Authorize]
public class ProductController:ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<ProductController> _logger;
    
    public ProductController(IMediator mediator,ILogger<ProductController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }
    [HttpPost("post")]
    public async Task<ActionResult<ProductResponseDto>> PostProduct(CreateProductDto dto)
    {
        var command = ProductObjectMappings.ToCreatProductCommand(dto, User.GetUserId());
        var result = await _mediator.Send(command);
        return  StatusCode(StatusCodes.Status201Created,result);
    }

    [HttpDelete("delete/{id}")]
    public async Task<ActionResult<bool>> DeleteProduct(Guid id)
    {
        var command = ProductObjectMappings.ToDeleteProductCommand(id,User.GetUserId());
        var result = await _mediator.Send(command);
        return StatusCode(StatusCodes.Status200OK, result);
    }
    [AllowAnonymous]
    [HttpGet("get/{id}")]
    public async Task<ActionResult<ProductResponseDto>> GetProductById(Guid id)
    {
        var query = ProductObjectMappings.ToGetProductByIdQuery(id);
        var result = await _mediator.Send(query);
        return StatusCode(StatusCodes.Status200OK, result);
    }
    [HttpGet("get-my-products")]
    public async Task<ActionResult<ProductResponseDto>> GetMyProductById()
    {
        
        var query = ProductObjectMappings.ToGetMyProductQuery(User.GetUserId());
        var result = await _mediator.Send(query);
        return StatusCode(StatusCodes.Status200OK, result);
    }

    [HttpPost("verify")]
    public async Task<ActionResult> VerifyProduct(VerifyProductRequestDto dto)
    {
        var query = ProductObjectMappings.ToVerifyProductQuery(dto);
        var result = await _mediator.Send(query);
        if (!result) throw ProductException.ProductNotFound();
        return StatusCode(StatusCodes.Status200OK, result);
        
    }
    [AllowAnonymous]
    [HttpGet("fetch-all")]
    public async Task<ActionResult<List<ProductResponseDto>>> GetAllProducts()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var userId = Guid.TryParse(userIdClaim, out var parsedId) ? parsedId : Guid.Empty;            
        var command = ProductObjectMappings.ToGetAllProductsQuery(userId);
        var result = await _mediator.Send(command);
        return StatusCode(StatusCodes.Status200OK, result);
    }
    [HttpPost("update-details/{id}")]
    public async Task<ActionResult> UpdateProductDetails(Guid id,UpdateProductDetailsDto dto)
    {
        var command = ProductObjectMappings.ToUpdateProductDetailsCommand(id,User.GetUserId(),dto);
        await _mediator.Send(command);
        return StatusCode(StatusCodes.Status200OK,"Product Detail updated");
    }
    
    [HttpPost("change-price/{id}")]
    public async Task<ActionResult> ChangePrice(Guid id,ChangePriceDto dto)
    {
        var command = ProductObjectMappings.ToChangePriceCommand(id,User.GetUserId(),dto);
        await _mediator.Send(command);
        return StatusCode(StatusCodes.Status200OK,"Product price updated");
    }
    [HttpPost("activate/{id}")]
    public async Task<ActionResult> ActivateProduct(Guid id)
    {
        var command = ProductObjectMappings.ToActivateProductCommand(id,User.GetUserId());
        await _mediator.Send(command);
        return StatusCode(StatusCodes.Status200OK,"Product activated successfully!");
    }
    [HttpPost("deactivate/{id}")]
    public async Task<ActionResult> DeActivateProduct(Guid id)
    {
        var command = ProductObjectMappings.ToDeActivateProductCommand(id,User.GetUserId());
        await _mediator.Send(command);
        return StatusCode(StatusCodes.Status200OK,"Product deactivated successfully!");
    }

    
}