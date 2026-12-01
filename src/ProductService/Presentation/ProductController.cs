using MediatR;
using Microsoft.AspNetCore.Mvc;
using ProductService.Application.Dto;
using ProductService.Domain.ProductException;
using ProductService.Utility;

namespace ProductService.Presentation;
[ApiController]
[Route("/api/product")]
public class ProductController:ControllerBase
{
    private readonly IMediator _mediator;

    public ProductController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("post")]
    public async Task<ActionResult<ProductResponseDto>> PostProduct(CreateProductDto dto)
    {
        try
        {
            var command = ProductObjectMappings.ToCreatProductCommand(dto);
            var result = await _mediator.Send(command);
            return  StatusCode(StatusCodes.Status201Created,result);
        }
        catch (ProductException pe)
        {
            return StatusCode(pe.StatusCode, pe.Message);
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
            return StatusCode(pe.StatusCode, pe.Message);
        }
    }
    [HttpGet("get/{id}")]
    public async Task<ActionResult<bool>> GetProductById(Guid id)
    {
        try
        {
            var command = ProductObjectMappings.ToGetProductByIdQuery(id);
            var result = await _mediator.Send(command);
            return StatusCode(StatusCodes.Status200OK, result);
        }
        catch (ProductException pe)
        {
            return StatusCode(pe.StatusCode, pe.Message);
        }
    }
    [HttpDelete("delete/{id}")]
    public async Task<ActionResult<bool>> GetAllProducts()
    {
        try
        {
            var command = ProductObjectMappings.ToGetAllProductsQuery();
            var result = await _mediator.Send(command);
            return StatusCode(StatusCodes.Status200OK, result);
        }
        catch (ProductException pe)
        {
            return StatusCode(pe.StatusCode, pe.Message);
        }
    }
}