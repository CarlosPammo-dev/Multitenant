using System.Linq.Expressions;
using University.API.Repository.Entities;

namespace University.API.Repository.Interfaces
{
    public interface IBaseRepository<T> : IDisposable where T : class, IEntityBase
    {
        Task<T> CreateAsync(T entity);
        Task<int> UpdateAsync(T entity);
        Task<int> DeleteAsync(T entity);
        Task<IEnumerable<T>> ReadAsync(Expression<Func<T, bool>> lambda);
    }
}
