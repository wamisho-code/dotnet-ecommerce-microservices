using System.ComponentModel.DataAnnotations;
using MediatR;

namespace OrderService.Application.Command;

public record CreateOrderDto
{
    [Required(ErrorMessage = "Product Id is required")]
    public Guid ProductId { get; init; }
    [Required(ErrorMessage = "Seller Id is required")]
    public Guid SellerId { get; init; }
    [Required(ErrorMessage = "Quantity is required")]
    [Range(1,int.MaxValue)]
    public int Quantity { get; init; }
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email address")]
    public string Email { get; init; }
}