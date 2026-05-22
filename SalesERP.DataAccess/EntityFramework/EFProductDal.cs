using Microsoft.EntityFrameworkCore;
using SalesERP.Business.Abstract;
using SalesERP.DataAccess.Concrete;
using SalesERP.DataAccess.Repositories;
using SalesERP.Entity.Concrete;

namespace SalesERP.DataAccess.EntityFramework
{
    public class EFProductDal : GenericRepository<Product>, IProductDal
    {
        private readonly SalesERPContext _context;

        public EFProductDal(SalesERPContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetProductsWithCategoryAsync()
        {
            return await _context.Products.Include(x => x.Category).OrderBy(x => x.ProductId).ToListAsync();
        }
    }
}
