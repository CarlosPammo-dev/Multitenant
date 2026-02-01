
namespace MultiTenantSample.Data.Entities;

public abstract class BaseTenantEntity
{
    public int Id { get; set; }
    public string TenantId { get; set; } = default!;
}
