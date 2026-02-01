namespace University.API.Repository.Entities
{
    public class EntityBase : IEntityBase
    {
        public Guid Id { get; set; }
        public bool IsDeleted { get; set; }
    }
}
