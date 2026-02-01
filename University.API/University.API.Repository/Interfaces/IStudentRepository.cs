using University.API.Repository.Entities;

namespace University.API.Repository.Interfaces
{
    public interface IStudentRepository : IBaseRepository<Student>
    {
        public Task<Student> GetStudentByIdAsync(Guid studentId);        
    }
}
