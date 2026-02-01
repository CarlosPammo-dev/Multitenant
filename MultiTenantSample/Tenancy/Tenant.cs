
namespace MultiTenantSample.Tenancy;

public class Tenant
{
    public string Id { get; set; } = default!;        // e.g. "acme", "contoso"
    public string Name { get; set; } = default!;
    public string? ConnectionString { get; set; }     // only used in per-tenant DB mode
}
