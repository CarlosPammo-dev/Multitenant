using University.API.Repository.Entities;

namespace University.API.Repository.Interfaces
{
    public interface IGradeRepository : IBaseRepository<Grade>
    {
        Task<IEnumerable<Grade>> GetStudentsGradeAsync(Guid studentId);
    }
}
