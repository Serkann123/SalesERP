
using SalesERP.Entity.Abstract;
using System.Linq.Expressions;

namespace SalesERP.Business.Abstract
{
    public interface IGenericDal<T> where T : class, IDeletable
    {
        Task<List<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
        Task CreateAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(T entity);
        IQueryable<T> GetQueryable(params Expression<Func<T, object>>[] includes);
    }
}
