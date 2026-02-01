using University.API.Repository.Tenancy;

namespace University.API.Resolver
{
    public class SubdomainResolver : IResolver
    {
        private readonly Dictionary<string, Tenant> _tenants;

        public SubdomainResolver(Dictionary<string, Tenant> tenants)
        {
            _tenants = tenants;
        }

        public Tenant? Resolve(HttpContext context)
        {
            var host = context.Request.Host.Host;
            var parts = host.Split('.');
            string? subdomain = null;
            if (parts.Length > 2)
            {
                subdomain = parts[0];
            }
            else if (host.Contains("localhost") && parts.Length >= 1)
            {
                subdomain = parts[0];
            }

            if (string.IsNullOrWhiteSpace(subdomain)) return null;
            var id = subdomain.ToLowerInvariant();

            return _tenants.TryGetValue(id, out var tenant) ? tenant : null;
        }
    }
}
