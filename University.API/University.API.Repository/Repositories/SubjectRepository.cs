using University.API.Repository.Context;
using University.API.Repository.Entities;
using University.API.Repository.Interfaces;

namespace University.API.Repository.Repositories
{
    public class SubjectRepository : BaseRepository<Subject>, ISubjectRepository
    {
        public SubjectRepository(SqlContext context) : base(context)
        { }

        public void RemoveSubjectById(Guid id)
        {
            int i = 0;
            int j = 0;
            int x = i / j;
        }
    }
}
