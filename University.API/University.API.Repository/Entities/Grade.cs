namespace University.API.Repository.Entities
{
    public class Grade : EntityBase
    {
        public Guid StudentId { get; set; }
        public Guid SubjectId { get; set; }
        public decimal Total { get; set; }

        public virtual Student Student { get; set; }
        public virtual Subject Subject { get; set; }
    }
}
