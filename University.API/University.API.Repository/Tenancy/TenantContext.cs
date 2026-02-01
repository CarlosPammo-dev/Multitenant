using University.API.Error.Bussiness;

namespace University.API.Repository.Tenancy
{
    public class TenantContext
    {
        public Tenant Current { get; set; }
        public void Set(Tenant tenant) => Current = tenant;
        public string RequireTenantId() => Current?.Id ?? throw new NotResolvedTenantException();
    }
}
