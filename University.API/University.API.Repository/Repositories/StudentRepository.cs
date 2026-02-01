using Microsoft.EntityFrameworkCore;
using University.API.Error.Bussiness;
using University.API.Repository.Context;
using University.API.Repository.Entities;
using University.API.Repository.Interfaces;

namespace University.API.Repository.Repositories
{
    public class StudentRepository : BaseRepository<Student>, IStudentRepository
    {
        public StudentRepository(SqlContext context) : base(context)
        {
        }

        public async Task<Student> GetStudentByIdAsync(Guid studentId)
        {
            var students = await ReadAsync(s => s.Id.Equals(studentId) && !s.IsDeleted);

            if (!students.Any())
            {
                throw new Exception("The student Id does not exists");
            }

            return students.First();
        }

        public override async Task<int> UpdateAsync(Student entity)
        {
            var valid = await Context.Set<Student>()
                .Where(p => !p.IsDeleted && p.Id.Equals(entity.Id))
                .ToListAsync();

            if (!valid.Any())
            {
                throw new NotValidStudentIdException();
            }

            return await base.UpdateAsync(entity);
        }
    }
}
