using Microsoft.EntityFrameworkCore;
using SalesERP.Business.Abstract;
using SalesERP.DataAccess.Concrete;
using SalesERP.DataAccess.Repositories;
using SalesERP.Entity.Concrete;

namespace SalesERP.DataAccess.EntityFramework
{
    public class EFCategoryDal : GenericRepository<Category>, ICategoryDal
    {
        private readonly SalesERPContext _context;

        public EFCategoryDal(SalesERPContext context) : base(context)
        {
            _context = context;
        }

        public override async Task<List<Category>> GetAllAsync()
        {
            return await _context.Categories.OrderBy(x => x.Name)
                .Where(x => x.Status == true).ToListAsync();
        }

        public async Task<bool> HasProductsAsync(int categoryId)
        {
            return await _context.Products.AnyAsync(x => x.CategoryId == categoryId && x.Status);
        }

        public async Task<bool> ExistsByNameAsync(string name, int? excludedCategoryId = null)
        {
            var normalizedName = name.Trim().ToLower();

            return await _context.Categories.AnyAsync(x =>
                x.Name.ToLower() == normalizedName &&
                (!excludedCategoryId.HasValue ||
                 x.CategoryId != excludedCategoryId.Value));
        }
    }
}
