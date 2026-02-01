
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace MultiTenantSample.Tenancy;

public class TenantMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<TenantMiddleware> _logger;

    public TenantMiddleware(RequestDelegate next, ILogger<TenantMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, TenantContext tenantContext, IEnumerable<ITenantResolver> resolvers)
    {
        foreach (var resolver in resolvers)
        {
            var tenant = resolver.Resolve(context);
            if (tenant is not null)
            {
                tenantContext.Set(tenant);
                _logger.LogDebug("Tenant resolved: {TenantId}", tenant.Id);
                break;
            }
        }

        if (tenantContext.Current is null)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsync("Tenant not specified. Use header X-Tenant or subdomain.");
            return;
        }

        await _next(context);
    }
}
