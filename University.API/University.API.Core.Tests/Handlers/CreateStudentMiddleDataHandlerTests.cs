using Moq;
using University.API.Core.Handlers;
using University.API.Error.Logs;
using University.API.Repository.Entities;
using University.API.Repository.Interfaces;
using Xunit;

namespace University.API.Core.Tests.Handlers
{
    public class CreateStudentMiddleDataHandlerTests
    {
        [Fact]
        public async Task CreateStudentSucessfullyTest()
        {
            var repository = new Mock<IStudentRepository>();
            var logger = new Mock<ILogger>();
            var student = new Student
            {
                Birthdate = DateTime.Now,
                Lastname = "Pammo",
                Name = "Carlos",
            };
            var request = new CreateStudentMiddleData(student);
            
            repository
            .Setup(
                repo => repo.CreateAsync(It.IsAny<Student>())
            )
            .ReturnsAsync(
                new Student
                { 
                    Id =  Guid.NewGuid(),
                    Name = student.Name,
                    Lastname = student.Lastname,                    
                }
            );


            var middleTier = new CreateStudentMiddleDataHandler(repository.Object, logger.Object);

            var actualResponse = await middleTier.Handle(request, new CancellationToken());

            Assert.NotNull(actualResponse);
            Assert.False(actualResponse.IsDeleted);            
        }
    }
}
