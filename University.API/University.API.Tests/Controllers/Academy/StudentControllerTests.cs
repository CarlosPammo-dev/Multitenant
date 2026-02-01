using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using University.API.Controllers.Academy;
using University.API.Core.DTOs;
using University.API.Core.Handlers;
using University.API.Random;
using University.API.Repository.Entities;
using University.API.Repository.Interfaces;
using Xunit;

namespace University.API.Tests.Controllers.Academy
{
    public class StudentControllerTests
    {

        private readonly Mock<IStudentRepository> _repository;
        private readonly Mock<IRandomTest> _random;
        private readonly Mock<IMediator> _mediator;
        private readonly Mock<IMapper> _mapper;

        public StudentControllerTests() 
        {
            _repository = new Mock<IStudentRepository>();
            _random = new Mock<IRandomTest>();
            _mediator = new Mock<IMediator>();
            _mapper = new Mock<IMapper>();
        }

        [Fact]
        public async Task CreateStudentFailTest()
        {
            
        }


        [Fact]
        public async Task CreateStudentTest()
        {            
            var id = Guid.NewGuid();
            var student = new Student
            {
                Name = "Carlos",
                Lastname = "Pammo"
            };

            _mediator
            .Setup(m => m.Send(It.IsAny<CreateStudentMiddleData>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Student
            {
                Id = id,
                Name = student.Name,
                Lastname = student.Lastname,
            });

            _mapper
                .Setup(m => m.Map<StudentDto>(It.IsAny<Student>()))
                .Returns(new StudentDto
                {
                    Id = id,
                    Name = student.Name,
                    Lastname = student.Lastname,                    
                });

            var controller = new StudentController
                (_repository.Object, _mapper.Object, _mediator.Object, _random.Object);

            ObjectResult? actual = await controller.CreateStudent(student) as ObjectResult;
            
            Assert.NotNull(actual);
            Assert.Equal(200, actual.StatusCode);
        }
    }
}
