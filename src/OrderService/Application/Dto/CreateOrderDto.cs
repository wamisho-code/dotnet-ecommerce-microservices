using System.ComponentModel.DataAnnotations;
using MediatR;

namespace OrderService.Application.Command;

public record CreateOrderDto
{
    [Required(ErrorMessage = "Product Id is required")]
    public Guid ProductId { get; set; }
    [Required(ErrorMessage = "Quantity is required")]
    [Range(1,int.MaxValue)]
    public int Quantity { get; set; }
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email address")]
    public string Email { get; set; }
}