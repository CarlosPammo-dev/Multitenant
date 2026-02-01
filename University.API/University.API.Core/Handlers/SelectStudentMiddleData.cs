using MediatR;
using University.API.Repository.Entities;

namespace University.API.Core.Handlers
{
    public class SelectStudentMiddleData : IRequest<Student>
    {
        public Guid StudentId { get; set; }

        public SelectStudentMiddleData(Guid studentId   )
        {
            StudentId = studentId;
        }
    }
}
