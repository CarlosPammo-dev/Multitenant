
using Microsoft.EntityFrameworkCore;
using MultiTenantSample.Data.Entities;
using MultiTenantSample.Tenancy;

namespace MultiTenantSample.Data;

public class AppDbContext : DbContext
{
    private readonly TenantContext _tenantContext;

    public DbSet<Customer> Customers => Set<Customer>();

    public AppDbContext(DbContextOptions<AppDbContext> options, TenantContext tenantContext)
        : base(options)
    {
        _tenantContext = tenantContext;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Global query filter by tenant
        modelBuilder.Entity<Customer>().HasQueryFilter(c => c.TenantId == _tenantContext.RequireTenantId());
        base.OnModelCreating(modelBuilder);
    }

    public override int SaveChanges()
    {
        StampTenantId();
        return base.SaveChanges();
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        StampTenantId();
        return await base.SaveChangesAsync(cancellationToken);
    }

    private void StampTenantId()
    {
        var tenantId = _tenantContext.RequireTenantId();
        foreach (var entry in ChangeTracker.Entries<BaseTenantEntity>())
        {
            if (entry.State == EntityState.Added && string.IsNullOrWhiteSpace(entry.Entity.TenantId))
            {
                entry.Entity.TenantId = tenantId;
            }
        }
    }
}
