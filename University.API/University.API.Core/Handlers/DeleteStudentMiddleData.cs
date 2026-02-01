using MediatR;

namespace University.API.Core.Handlers
{
    public class DeleteStudentMiddleData : IRequest<int>
    {
        public Guid StudentId { get; set; }

        public DeleteStudentMiddleData(Guid studentId)
        {
            StudentId = studentId;
        }
    }
}
