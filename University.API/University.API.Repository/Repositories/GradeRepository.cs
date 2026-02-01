using University.API.Repository.Context;
using University.API.Repository.Entities;
using University.API.Repository.Interfaces;

namespace University.API.Repository.Repositories
{
    public class GradeRepository : BaseRepository<Grade>, IGradeRepository
    {
        public GradeRepository(SqlContext context) : base(context)
        { }

        public async Task<IEnumerable<Grade>> GetStudentsGradeAsync(Guid studentId)
        {
            return await ReadAsync(grade => grade.StudentId.Equals(studentId));
        }
    }
}
