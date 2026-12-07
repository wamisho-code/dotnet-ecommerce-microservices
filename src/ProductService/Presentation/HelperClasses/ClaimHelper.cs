using System.Security.Claims;
using ProductService.Domain.ProductException;

namespace ProductService.Presentation.HelperClasses;

public static class ClaimHelper
{
    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        var raw = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(raw, out var id) && id != Guid.Empty
            ? id
            : throw ProductException.AccountNotFound();
    }

}