using MediatR;
using University.API.Repository.Entities;

namespace University.API.Core.Handlers
{
    public class CreateStudentMiddleData : IRequest<Student>
    {
        public Student Student { get; set; }

        public CreateStudentMiddleData(Student student) 
        {
            Student = student;
        }
    }
}
