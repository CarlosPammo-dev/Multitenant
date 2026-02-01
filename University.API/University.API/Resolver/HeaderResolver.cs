using University.API.Repository.Tenancy;

namespace University.API.Resolver
{
    public class HeaderResolver : IResolver
    {
        private readonly Dictionary<string, Tenant> _tenants;

        public HeaderResolver(Dictionary<string, Tenant> tenants)
        {
            _tenants = tenants;
        }

        public Tenant? Resolve(HttpContext context)
        {
            Tenant? response = null;
            if (context.Request.Headers.TryGetValue("X-Tenant", out var values))
            {
                var id = values.ToString().Trim().ToLowerInvariant();
                if (_tenants.TryGetValue(id, out var tenant))
                {
                    response = tenant;
                }
            }
            return response;
        }
    }
}
