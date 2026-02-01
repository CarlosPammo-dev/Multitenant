using MediatR;
using University.API.Repository.Interfaces;

namespace University.API.Core.Handlers
{
    public class UpdateStudentMiddleDataHandler : IRequestHandler<UpdateStudentMiddleData, int>
    {
        private readonly IStudentRepository _studentRepository;

        public UpdateStudentMiddleDataHandler(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async Task<int> Handle(UpdateStudentMiddleData request, CancellationToken cancellationToken)
        {
            var student = await _studentRepository.GetStudentByIdAsync(request.StudentId);
            
            return student != null ? await _studentRepository.UpdateAsync(student) : 0;
        }
    }
}
