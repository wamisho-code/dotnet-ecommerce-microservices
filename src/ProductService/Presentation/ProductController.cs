using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductService.Application.Dto;
using ProductService.Domain.ProductException;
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
        try
        {
            var sellerId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var command = ProductObjectMappings.ToCreatProductCommand(dto,sellerId);
            var result = await _mediator.Send(command);
            return  StatusCode(StatusCodes.Status201Created,result);
        }
        catch (ProductException pe)
        {
            if (pe.StatusCode >= 500)
            {
                _logger.LogError(pe, pe.Message);
                return StatusCode(pe.StatusCode, "Something went wrong!");
            }
            return StatusCode(pe.StatusCode, pe.Message);
        }catch (Exception e)
        {
            _logger.LogError(e,e.Message);
            return StatusCode(StatusCodes.Status500InternalServerError, "Something went wrong!");
        }
    }

    [HttpDelete("delete/{id}")]
    public async Task<ActionResult<bool>> DeleteProduct(Guid id)
    {
        try
        {
            var command = ProductObjectMappings.ToDeleteProductCommand(id);
            var result = await _mediator.Send(command);
            return StatusCode(StatusCodes.Status200OK, result);
        }
        catch (ProductException pe)
        {
            if (pe.StatusCode >= 500)
            {
                _logger.LogError(pe, pe.Message);
                return StatusCode(pe.StatusCode, "Something went wrong!");
            }
            return StatusCode(pe.StatusCode, pe.Message);
        }catch (Exception e)
        {
            _logger.LogError(e,e.Message);
            return StatusCode(StatusCodes.Status500InternalServerError, "Something went wrong!");
        }
    }
    [AllowAnonymous]
    [HttpGet("get/{id}")]
    public async Task<ActionResult<ProductResponseDto>> GetProductById(Guid id)
    {
        try
        {
            var query = ProductObjectMappings.ToGetProductByIdQuery(id);
            var result = await _mediator.Send(query);
            return StatusCode(StatusCodes.Status200OK, result);
        }
        catch (ProductException pe)
        {
            if (pe.StatusCode >= 500)
            {
                _logger.LogError(pe, pe.Message);
                return StatusCode(pe.StatusCode, "Something went wrong!");
            }
            return StatusCode(pe.StatusCode, pe.Message);
        }catch (Exception e)
        {
            _logger.LogError(e,e.Message);
            return StatusCode(StatusCodes.Status500InternalServerError, "Something went wrong!");
        }
    }
    [HttpGet("get-my-product")]
    public async Task<ActionResult<ProductResponseDto>> GetMyProductById()
    {
        try
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            Guid? userId = Guid.TryParse(userIdClaim, out var parsedId) ? parsedId : null;
            if (!Guid.TryParse(userIdClaim, out var userId))
                throw ProductException.AccountNotFound();
            var query = ProductObjectMappings.ToGetMyProductQuery(userId!!);
            var result = await _mediator.Send(query);
            return StatusCode(StatusCodes.Status200OK, result);
        }
        catch (ProductException pe)
        {
            if (pe.StatusCode >= 500)
            {
                _logger.LogError(pe, pe.Message);
                return StatusCode(pe.StatusCode, "Something went wrong!");
            }
            return StatusCode(pe.StatusCode, pe.Message);
        }catch (Exception e)
        {
            _logger.LogError(e,e.Message);
            return StatusCode(StatusCodes.Status500InternalServerError, "Something went wrong!");
        }
    }

    [HttpPost("verify")]
    public async Task<ActionResult> VerifyProduct(VerifyProductRequestDto dto)
    {
        try
        {
            _logger.LogInformation($"Sellerid: {dto.SellerId}\nproductId:{dto.ProductId}");
            
            var query = ProductObjectMappings.ToVerifyProductQuery(dto);
            var result = await _mediator.Send(query);
            if (result == false)
                throw ProductException.ProductNotFound();
            return StatusCode(StatusCodes.Status200OK, result);
        }
        catch (ProductException pe)
        {
            if (pe.StatusCode >= 500)
            {
                _logger.LogError(pe, pe.Message);
                return StatusCode(pe.StatusCode, "Something went wrong!");
            }
            return StatusCode(pe.StatusCode, pe.Message);
        }catch (Exception e)
        {
            _logger.LogError(e,e.Message);
            return StatusCode(StatusCodes.Status500InternalServerError, "Something went wrong!");
        }
        
    }
    [AllowAnonymous]
    [HttpGet("fetch-all")]
    public async Task<ActionResult<bool>> GetAllProducts()
    {
        try
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userId = Guid.TryParse(userIdClaim, out var parsedId) ? parsedId : Guid.Empty;            var command = ProductObjectMappings.ToGetAllProductsQuery(userId);
            var result = await _mediator.Send(command);
            return StatusCode(StatusCodes.Status200OK, result);
        }
        catch (ProductException pe)
        {
            if (pe.StatusCode >= 500)
            {
                _logger.LogError(pe, pe.Message);
                return StatusCode(pe.StatusCode, "Something went wrong!");
            }
            return StatusCode(pe.StatusCode, pe.Message);
        }catch (Exception e)
        {
            _logger.LogError(e,e.Message);
            return StatusCode(StatusCodes.Status500InternalServerError, "Something went wrong!");
        }
    }
    [HttpPost("update-details/{id}")]
    public async Task<ActionResult> UpdateProductDetails(Guid id,UpdateProductDetailsDto dto)
    {
        try
        {
            var command = ProductObjectMappings.ToUpdateProductDetailsCommand(id,dto);
            await _mediator.Send(command);
            return StatusCode(StatusCodes.Status200OK,"Product Detail updated");
        }
        catch (ProductException pe)
        {
            if (pe.StatusCode >= 500)
            {
                _logger.LogError(pe, pe.Message);
                return StatusCode(pe.StatusCode, "Something went wrong!");
            }
            return StatusCode(pe.StatusCode, pe.Message);
        }catch (Exception e)
        {
            _logger.LogError(e,e.Message);
            return StatusCode(StatusCodes.Status500InternalServerError, "Something went wrong!");
        }
    }
    
    [HttpPost("change-price/{id}")]
    public async Task<ActionResult> ChangePrice(Guid id,ChangePriceDto dto)
    {
        try
        {
            var command = ProductObjectMappings.ToChangePriceCommand(id,dto);
            await _mediator.Send(command);
            return StatusCode(StatusCodes.Status200OK,"Product price updated");
        }
        catch (ProductException pe)
        {
            if (pe.StatusCode >= 500)
            {
                _logger.LogError(pe, pe.Message);
                return StatusCode(pe.StatusCode, "Something went wrong!");
            }
            return StatusCode(pe.StatusCode, pe.Message);
        }catch (Exception e)
        {
            _logger.LogError(e,e.Message);
            return StatusCode(StatusCodes.Status500InternalServerError, "Something went wrong!");
        }
    }
    [HttpPost("activate/{id}")]
    public async Task<ActionResult> ActivateProduct(Guid id)
    {
        try
        {
            var command = ProductObjectMappings.ToActivateProductCommand(id);
            await _mediator.Send(command);
            return StatusCode(StatusCodes.Status200OK,"Product activated successfully!");
        }
        catch (ProductException pe)
        {
            if (pe.StatusCode >= 500)
            {
                _logger.LogError(pe, pe.Message);
                return StatusCode(pe.StatusCode, "Something went wrong!");
            }
            return StatusCode(pe.StatusCode, pe.Message);
        }catch (Exception e)
        {
            _logger.LogError(e,e.Message);
            return StatusCode(StatusCodes.Status500InternalServerError, "Something went wrong!");
        }
    }
    [HttpPost("deactivate/{id}")]
    public async Task<ActionResult> DeActivateProduct(Guid id)
    {
        try
        {
            var command = ProductObjectMappings.ToDeActivateProductCommand(id);
            await _mediator.Send(command);
            return StatusCode(StatusCodes.Status200OK,"Product deactivated successfully!");
        }
        catch (ProductException pe)
        {
            if (pe.StatusCode >= 500)
            {
                _logger.LogError(pe, pe.Message);
                return StatusCode(pe.StatusCode, "Something went wrong!");
            }
            return StatusCode(pe.StatusCode, pe.Message);
        }catch (Exception e)
        {
            _logger.LogError(e,e.Message);
            return StatusCode(StatusCodes.Status500InternalServerError, "Something went wrong!");
        }
    }

    
}