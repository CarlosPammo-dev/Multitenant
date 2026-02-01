using Microsoft.AspNetCore.Mvc;
using University.API.Repository.Interfaces;

namespace University.API.Controllers.Academy
{
    [ApiController]
    [Route("[controller]")]
    public class SubjectController : ControllerBase
    {

        private readonly ISubjectRepository _repository;
        public SubjectController(ISubjectRepository repository) 
        { 
            _repository = repository;
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteSubject(Guid subjectId)
        {
            _repository.RemoveSubjectById(subjectId);

            return Ok();            
        }
    }
}
