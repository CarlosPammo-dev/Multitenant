
using Microsoft.AspNetCore.Http;

namespace MultiTenantSample.Tenancy;

public class SubdomainTenantResolver : ITenantResolver
{
    private readonly Dictionary<string, Tenant> _tenants;

    public SubdomainTenantResolver(Dictionary<string, Tenant> tenants)
        => _tenants = tenants;

    public Tenant? Resolve(HttpContext ctx)
    {
        var host = ctx.Request.Host.Host; // e.g., acme.localhost or contoso.example.com
        var parts = host.Split('.');
        string? subdomain = null;
        if (parts.Length > 2)
        {
            subdomain = parts[0];
        }
        else if (host.Contains("localhost") && parts.Length >= 1)
        {
            // allow acme.localhost (parts[0] == 'acme')
            subdomain = parts[0];
        }

        if (string.IsNullOrWhiteSpace(subdomain)) return null;
        var id = subdomain.ToLowerInvariant();

        return _tenants.TryGetValue(id, out var tenant) ? tenant : null;
    }
}
