namespace University.API.Repository.Entities
{
    public class Student : EntityBase
    {
        public string Name { get; set; }
        public string Lastname { get; set; }
        public DateTime Birthdate { get; set; }
    }
}
