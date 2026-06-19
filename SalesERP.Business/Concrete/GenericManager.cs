using SalesERP.Business.Abstract;
using SalesERP.Entity.Abstract;
using System.Linq.Expressions;

namespace SalesERP.Business.Concrete
{
    public class GenericManager<T> : IGenericService<T> where T : class, IDeletable
    {
        private readonly IGenericDal<T> _genericDal;

        public GenericManager(IGenericDal<T> genericDal)
        {
            _genericDal = genericDal;
        }

        public IGenericDal<T> GenericDal => _genericDal;

        public virtual async Task<List<T>> TGetAllAsync()
        {
            return await _genericDal.GetAllAsync();
        }

        public virtual async Task<T> TGetByIdAsync(int id)
        {
            return await _genericDal.GetByIdAsync(id);
        }

        public virtual async Task TCreateAsync(T entity)
        {
            await _genericDal.CreateAsync(entity);
        }

        public virtual async Task TUpdateAsync(T entity)
        {
            await _genericDal.UpdateAsync(entity);
        }

        public virtual async Task TDeleteAsync(T entity)
        {
            await _genericDal.DeleteAsync(entity);
        }

        public virtual IQueryable<T> TGetQueryable(params Expression<Func<T, object>>[] includes)
        {
            return _genericDal.GetQueryable(includes);
        }
    }
}
