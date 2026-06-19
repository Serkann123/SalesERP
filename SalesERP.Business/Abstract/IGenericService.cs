using SalesERP.Entity.Abstract;
using System.Linq.Expressions;

namespace SalesERP.Business.Abstract
{
    public interface IGenericService<T> where T : class, IDeletable
    {
        Task<List<T>> TGetAllAsync();
        Task<T> TGetByIdAsync(int id);
        Task TCreateAsync(T entity);
        Task TUpdateAsync(T entity);
        Task TDeleteAsync(T entity);

        // Parametre girilmezse tablonun ham sorgusunu, girilirse ilişkili tabloları (Include)
        // getiren. Veri tabanına gitmeden önce üzerinde filtreleme veya sıralama yapmana
        // izin veren dinamik bir sorgu (IQueryable) nesnesi döner.
        IQueryable<T> TGetQueryable(params Expression<Func<T, object>>[] includes);
    }
}
