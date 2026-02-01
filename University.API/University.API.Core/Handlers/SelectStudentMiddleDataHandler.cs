using MediatR;
using University.API.Repository.Entities;
using University.API.Repository.Interfaces;

namespace University.API.Core.Handlers
{
    public class SelectStudentMiddleDataHandler : IRequestHandler<SelectStudentMiddleData, Student>
    {
        private readonly IStudentRepository _repository;

        public SelectStudentMiddleDataHandler(IStudentRepository repository)
        {
            _repository = repository;
        }

        public async Task<Student> Handle(SelectStudentMiddleData request, CancellationToken cancellationToken)
        {
            return await _repository.GetStudentByIdAsync(request.StudentId);
        }
    }
}
