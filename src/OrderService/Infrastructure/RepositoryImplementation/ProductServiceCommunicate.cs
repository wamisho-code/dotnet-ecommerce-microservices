using System.Net;
using OrderService.Application.Command;
using OrderService.Application.Repository;
using OrderService.Domain.OrderException;

namespace OrderService.Infrastructure.RepositoryImplementation;

public class ProductServiceCommunicate:IProductServiceCommunicate
{
    private readonly HttpClient _httpClient;
    

    public ProductServiceCommunicate(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    

    public async Task<bool> VerifyProductAsync(VerifyProductRequestDto dto, CancellationToken cancellation)
    {
        try
        {
            var result = await _httpClient
                .PostAsJsonAsync("verify", dto, cancellation);
            if (result.StatusCode == HttpStatusCode.NotFound)
                return false;
            result.EnsureSuccessStatusCode();
            return true;
        }catch (OrderException oe)
        {
            throw;
        }
        catch (Exception e)
        {
            throw OrderException.SomethingWentWrong(e);
        }
    }
}