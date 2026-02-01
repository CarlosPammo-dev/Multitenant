
using Microsoft.AspNetCore.Http;

namespace MultiTenantSample.Tenancy;

public interface ITenantResolver
{
    /// Resolves a Tenant from the incoming request, or null if not found.
    Tenant? Resolve(HttpContext httpContext);
}
