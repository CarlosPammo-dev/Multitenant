
using Microsoft.AspNetCore.Http;

namespace MultiTenantSample.Tenancy;

public class HeaderTenantResolver : ITenantResolver
{
    private readonly Dictionary<string, Tenant> _tenants;

    public HeaderTenantResolver(Dictionary<string, Tenant> tenants)
        => _tenants = tenants;

    public Tenant? Resolve(HttpContext ctx)
    {
        if (ctx.Request.Headers.TryGetValue("X-Tenant", out var values))
        {
            var id = values.ToString().Trim().ToLowerInvariant();
            if (_tenants.TryGetValue(id, out var tenant))
                return tenant;
        }
        return null;
    }
}
