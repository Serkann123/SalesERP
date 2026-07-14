
using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Abstract
{
    public interface ICategoryService : IGenericService<Category>
    {
        Task<bool> TDeleteIfUnusedAsync(Category category);
    }
}
