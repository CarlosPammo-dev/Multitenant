namespace University.API.Repository.Tenancy
{
    public class Tenant
    {
        public string Id { get; set; } = default;
        public string Name { get; set; } = default;
        public string ConnectionString { get; set; }
    }
}
