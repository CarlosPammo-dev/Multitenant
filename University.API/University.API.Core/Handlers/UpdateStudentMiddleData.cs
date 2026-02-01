using MediatR;
using University.API.Repository.Entities;

namespace University.API.Core.Handlers
{
    public class UpdateStudentMiddleData : IRequest<int>
    {
        public Student Student { get; set; }
        public Guid StudentId { get; set; }
        public UpdateStudentMiddleData(Guid studentId, Student student)
        {
            Student = student;
            StudentId = studentId;
        }
    }
}
