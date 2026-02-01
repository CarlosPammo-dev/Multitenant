using University.API.Repository.Tenancy;

namespace University.API.Resolver
{
    public interface IResolver
    {
        Tenant? Resolve(HttpContext context);
    }
}
