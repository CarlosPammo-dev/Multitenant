
namespace MultiTenantSample.Data.Entities;

public class Customer : BaseTenantEntity
{
    public string Name { get; set; } = default!;
    public string Email { get; set; } = default!;
}
