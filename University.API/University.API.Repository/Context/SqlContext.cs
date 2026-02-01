using Microsoft.EntityFrameworkCore;
using University.API.Repository.Entities;

namespace University.API.Repository.Context
{
    public class SqlContext : DbContext
    {
        public static string SCHEMA = "dbo";

        public SqlContext(DbContextOptions<SqlContext> options) 
            : base(options) 
        {  }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            ChangeTracker.DetectChanges();
            var entries = ChangeTracker
                .Entries()
                .Where(entry => entry.State.Equals(EntityState.Deleted));

            if (entries.Any())
            {
                foreach (var entry in entries)
                {
                    var entity = (IEntityBase)entry.Entity;
                    entity.IsDeleted = true;
                    entry.State = EntityState.Modified;
                }
            }

            return base.SaveChangesAsync(cancellationToken);
        }
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(SqlContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
