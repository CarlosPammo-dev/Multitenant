using University.API.Repository.Entities;

namespace University.API.Repository.Interfaces
{
    public interface ISubjectRepository :  IBaseRepository<Subject>
    {
        void RemoveSubjectById(Guid id);
    }
}
