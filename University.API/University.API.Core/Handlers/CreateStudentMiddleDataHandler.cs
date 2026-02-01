using MediatR;
using University.API.Error.Logs;
using University.API.Repository.Entities;
using University.API.Repository.Interfaces;

namespace University.API.Core.Handlers
{
    public class CreateStudentMiddleDataHandler : IRequestHandler<CreateStudentMiddleData, Student>
    {
        private readonly IStudentRepository _repository;
        private readonly ILogger _logger;
       
        public CreateStudentMiddleDataHandler(IStudentRepository repository, ILogger logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<Student> Handle(CreateStudentMiddleData request, CancellationToken cancellationToken)
        {
            _logger.Log(Error.Severity.INFORMATION, "Creating a new Student");

            var response = await _repository.CreateAsync(request.Student);
            return response;
        }
    }
}
