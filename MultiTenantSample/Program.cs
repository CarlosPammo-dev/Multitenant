
using Microsoft.EntityFrameworkCore;
using MultiTenantSample.Data;
using MultiTenantSample.Tenancy;

var builder = WebApplication.CreateBuilder(args);

// Demo tenants registry
var tenants = new Dictionary<string, Tenant>(StringComparer.OrdinalIgnoreCase)
{
    ["acme"] = new Tenant { Id = "acme", Name = "Acme Inc", ConnectionString = "Server=CPAMMOP-NH01;Database=acme;Uid=cfpp;Pwd=Password1!;TrustServerCertificate=True;" },
    ["contoso"] = new Tenant { Id = "contoso", Name = "Contoso Ltd", ConnectionString = "Server=CPAMMOP-NH01;Database=costoso;Uid=cfpp;Pwd=Password1!;TrustServerCertificate=True;" }
};

// Services
builder.Services.AddScoped<TenantContext>();

// Register resolvers (order matters)
builder.Services.AddSingleton<ITenantResolver>(new HeaderTenantResolver(tenants));
builder.Services.AddSingleton<ITenantResolver>(new SubdomainTenantResolver(tenants));

// DbContext with late-bound connection string
builder.Services.AddDbContext<AppDbContext>((sp, options) =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    var tenantCtx = sp.GetRequiredService<TenantContext>();

    var usePerTenantDb = Environment.GetEnvironmentVariable("USE_PER_TENANT_DB") == "true";
    if (usePerTenantDb)
    {
        var tenant = tenantCtx.Current ?? throw new InvalidOperationException("Tenant not resolved yet.");
        options.UseSqlite(tenant.ConnectionString);
    }
    else
    {
        var shared = config.GetConnectionString("SharedDb")!;
        options.UseSqlite(shared);
    }
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Tenant resolution should happen early
app.UseMiddleware<TenantMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
