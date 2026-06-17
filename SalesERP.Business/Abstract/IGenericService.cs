
using System.Linq.Expressions;

namespace SalesERP.Business.Abstract
{
    public interface IGenericService<T> where T : class
    {
        Task<List<T>> TGetAllAsync();
        Task<T> TGetByIdAsync(int id);
        Task TCreateAsync(T entity);
        Task TUpdateAsync(T entity);
        Task TDeleteAsync(T entity);

        // Alt sınıflardan gelen GenericDal nesnesini bağlayarak TGetQueryable metodunun
        // interface içinde çalışmasını sağlar.
        protected IGenericDal<T> GenericDal { get; }

        IQueryable<T> TGetQueryable(params Expression<Func<T, object>>[] includes)
        {
            return GenericDal.GetQueryable(includes);
        }
    }
}
