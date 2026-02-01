
namespace MultiTenantSample.Tenancy;

public class TenantContext
{
    public Tenant? Current { get; private set; }

    public void Set(Tenant tenant) => Current = tenant;

    public string RequireTenantId()
        => Current?.Id ?? throw new InvalidOperationException("No tenant resolved for this request.");
}
