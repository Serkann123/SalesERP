using Microsoft.EntityFrameworkCore;
using SalesERP.Business.Abstract;
using SalesERP.DataAccess.Concrete;
using SalesERP.DataAccess.Repositories;
using SalesERP.Entity.Concrete;

namespace SalesERP.DataAccess.EntityFramework
{
    public class EFProductEntryDal : GenericRepository<ProductEntry>, IProductEntryDal
    {
        private readonly SalesERPContext _context;

        public EFProductEntryDal(SalesERPContext context) : base(context)
        {
            _context = context;
        }

        public override async Task<List<ProductEntry>> GetAllAsync()
        {
            return await _context.ProductEntries
                .Include(x => x.Product)
                .Include(x => x.Product.Category)
                .Where(x => x.Status == true)
                .OrderBy(x => x.ProductEntryId)
                .ToListAsync();
        }
    }
}