namespace University.API.Core.DTOs
{
    public class GradeDto
    {
        public decimal Total { get; set; }
        public StudentDto Student { get; set; }
        public SubjectDto Subject { get; set; }
    }
}
