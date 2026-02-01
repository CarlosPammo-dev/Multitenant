
# MultiTenantSample (ASP.NET Core + EF Core)

A practical, ready-to-run sample showing two multi-tenancy strategies in C#:

1. **Shared database** (one DB with a `TenantId` discriminator via EF Core Global Query Filters)
2. **Per-tenant database** (dynamic connection string based on resolved tenant)

The app resolves the tenant from either an **HTTP header `X-Tenant`** or a **subdomain**. A per-request `TenantContext` is injected into DbContext and controllers.

---

## Requirements
- .NET 8 SDK
- SQLite (bundled with `Microsoft.EntityFrameworkCore.Sqlite`)

## Quick Start

```bash
# Run (Development)
dotnet run --project MultiTenantSample
```

Create data for two tenants:

```bash
# Tenant: acme
curl -X POST http://localhost:5000/api/customers \
  -H "Content-Type: application/json" \
  -H "X-Tenant: acme" \
  -d '{"name":"Alice","email":"alice@acme.com"}'

# Tenant: contoso
curl -X POST http://localhost:5000/api/customers \
  -H "Content-Type: application/json" \
  -H "X-Tenant: contoso" \
  -d '{"name":"Bob","email":"bob@contoso.com"}'
```

Fetch per-tenant customers (global query filter ensures isolation):

```bash
curl -H "X-Tenant: acme" http://localhost:5000/api/customers
curl -H "X-Tenant: contoso" http://localhost:5000/api/customers
```

### Switch to Per-Tenant Databases

```bash
# macOS/Linux
export USE_PER_TENANT_DB=true

# Windows (PowerShell)
$env:USE_PER_TENANT_DB = "true"

# Run
dotnet run --project MultiTenantSample
```

In per-tenant mode, EF Core binds to `Tenant.ConnectionString` (e.g., `acme.db`, `contoso.db`).

---

## Project Structure
```
MultiTenantSample/
 ├─ Program.cs
 ├─ appsettings.json
 ├─ Tenancy/
 │   ├─ Tenant.cs
 │   ├─ TenantContext.cs
 │   ├─ ITenantResolver.cs
 │   ├─ HeaderTenantResolver.cs
 │   ├─ SubdomainTenantResolver.cs
 │   └─ TenantMiddleware.cs
 ├─ Data/
 │   ├─ AppDbContext.cs
 │   └─ Entities/
 │       ├─ Customer.cs
 │       └─ BaseTenantEntity.cs
 └─ Controllers/
     └─ CustomersController.cs
```

## Notes for Production
- Add auth + tenant claims validation.
- Index `TenantId` on shared DB; manage migrations per tenant for per-DB mode.
- Cache tenant registry and handle missing tenants.
- Consider seeding and observability (structured logs with tenant id).

## License
MIT
