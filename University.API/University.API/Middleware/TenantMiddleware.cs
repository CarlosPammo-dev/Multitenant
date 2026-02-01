using University.API.Repository.Tenancy;
using University.API.Resolver;

namespace University.API.Middleware
{
    public class TenantMiddleware
    {
        private readonly RequestDelegate _next;

        public TenantMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext, TenantContext tenantContext, IEnumerable<IResolver> resolvers)        
        {
            foreach (var resolver in resolvers)
            {
                var tenant = resolver.Resolve(httpContext);
                if (tenant is not null) 
                {
                    tenantContext.Set(tenant);
                }
            }

            if (tenantContext.Current is null)
            {
                httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
                await httpContext.Response.WriteAsync("Tenant not specified. Use header X-Tenant or subdomain.");
                return;
            }

            await _next(httpContext);
        }
    }
}
