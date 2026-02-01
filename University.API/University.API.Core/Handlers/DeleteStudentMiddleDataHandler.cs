using MediatR;
using University.API.Random;
using University.API.Repository.Interfaces;

namespace University.API.Core.Handlers
{
    public class DeleteStudentMiddleDataHandler : IRequestHandler<DeleteStudentMiddleData, int>
    {
        private readonly IStudentRepository _studentRepository;
        private readonly IRandomTest _random;

        public DeleteStudentMiddleDataHandler(IStudentRepository studentRepository, IRandomTest random)
        {
            _studentRepository = studentRepository;
            _random = random;
        }

        public async Task<int> Handle(DeleteStudentMiddleData request, CancellationToken cancellationToken)
        {            
            var student = await _studentRepository.GetStudentByIdAsync(request.StudentId);
            _random.Test();

            return student != null ? await _studentRepository.DeleteAsync(student) : 0;
        }
    }
}
