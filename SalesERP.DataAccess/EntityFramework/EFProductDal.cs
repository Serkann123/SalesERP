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

        public override async Task<List<Product>> GetAllAsync()
        {
            return await _context.Products
                .Include(x => x.Category) 
                .Where(x => x.Status == true)
                .OrderBy(x => x.ProductId)
                .ToListAsync();
        }

        public IQueryable<Product> GetProductsQueryWithCategory()
        {
            return _context.Products.Include(x => x.Category).AsQueryable();
        }
    }
}