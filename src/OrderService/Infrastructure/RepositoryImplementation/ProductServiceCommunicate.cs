using System.Net;
using Microsoft.AspNetCore.Http;
using OrderService.Application.Command;
using OrderService.Application.Repository;
using OrderService.Domain.OrderException;

namespace OrderService.Infrastructure.RepositoryImplementation;

public class ProductServiceCommunicate : IProductServiceCommunicate
{
    private readonly HttpClient _httpClient;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ProductServiceCommunicate(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
    {
        _httpClient = httpClient;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<bool> VerifyProductAsync(VerifyProductRequestDto dto, CancellationToken cancellation)
    {
        try
        {
            var token = _httpContextAccessor.HttpContext?.Request.Headers["Authorization"].ToString();
            
            using var request = new HttpRequestMessage(HttpMethod.Post, "verify")
            {
                Content = JsonContent.Create(dto)
            };

            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.TryAddWithoutValidation("Authorization", token);
            }

            var result = await _httpClient.SendAsync(request, cancellation);

            if (result.StatusCode == HttpStatusCode.NotFound)
                return false;

            result.EnsureSuccessStatusCode();
            return true;
        }
        catch (OrderException)
        {
            throw;
        }
        catch (Exception e)
        {
            throw OrderException.SomethingWentWrong(e);
        }
    }
}