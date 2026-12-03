using OrderService.Application.Command;

namespace OrderService.Application.Repository;

public interface IProductServiceCommunicate
{
    Task<bool> VerifyProductAsync(VerifyProductRequestDto dto, CancellationToken cancellation);

}