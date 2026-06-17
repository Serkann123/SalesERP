using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Abstract
{
    public interface IProductService : IGenericService<Product>
    {
        public IQueryable<Product> TGetProductsQueryWithCategory();
    }
}
