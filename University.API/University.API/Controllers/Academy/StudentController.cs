using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using University.API.Core.DTOs;
using University.API.Core.Handlers;
using University.API.Random;
using University.API.Repository.Entities;
using University.API.Repository.Interfaces;

namespace University.API.Controllers.Academy
{
    [ApiController]
    [Route("[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentRepository _repository;
        private readonly IRandomTest _random;
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;
        public StudentController(
            IStudentRepository repository,
            IMapper mapper,
            IMediator mediator,
            IRandomTest random) 
        { 
            _repository = repository;
            _mapper = mapper;
            _mediator = mediator;
            _random = random;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllStudents()
        {
            var students = await _repository.ReadAsync(x => !x.IsDeleted);
            var response = _mapper.Map<IEnumerable<StudentDto>>(students);

            return Ok(response);
        }

        [HttpGet("{studentId}")]
        public async Task<IActionResult> GetStudentById([Required] Guid studentId)
        {
            var middle = new SelectStudentMiddleData(studentId);
            var student = await _mediator.Send(middle);
            var response = _mapper.Map<StudentDto>(student);

            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateStudent(Student student)
        {
            var middle = new CreateStudentMiddleData(student);
            var response = await _mediator.Send(middle);

            return Ok(_mapper.Map<StudentDto>(response));
        }

        [HttpPut("studentId")]
        public async Task<IActionResult> UpdateStudent([Required] Guid studentId, Student student)
        {
            var middle = new UpdateStudentMiddleData(studentId, student);
            var response = await _mediator.Send(middle);
            _random.Test();

            if (response == 0)
            {
                return NotFound();
            }
            return Ok();
        }

        [HttpDelete("studentId")]
        public async Task<IActionResult> DeleteStudent([Required] Guid studentId)
        {           
            var middle = new DeleteStudentMiddleData(studentId);
            var response = await _mediator.Send(middle);

            if (response == 0)
            {
                return NotFound();
            }
            return Ok();
        }        
    }
}
