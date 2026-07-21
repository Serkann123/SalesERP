using Microsoft.EntityFrameworkCore;
using SalesERP.Business.Abstract;
using SalesERP.DataAccess.Concrete;
using SalesERP.DataAccess.Repositories;
using SalesERP.Entity.Concrete;

namespace SalesERP.DataAccess.EntityFramework;

public class EFCategoryDal : GenericRepository<Category>, ICategoryDal
{
    private readonly SalesERPContext _context;

    public EFCategoryDal(SalesERPContext context) : base(context)
    {
        _context = context;
    }

    public override Task<List<Category>> GetAllAsync()
    {
        return _context.Categories
            .AsNoTracking()
            .Where(x => x.Status)
            .OrderBy(x => x.Name)
            .ToListAsync();
    }

    public Task<bool> HasActiveProductsAsync(
        int categoryId,
        CancellationToken cancellationToken = default)
    {
        return _context.Products
            .AsNoTracking()
            .AnyAsync(
                x => x.CategoryId == categoryId &&
                     x.Status,
                cancellationToken);
    }

    public Task<Category?>
        GetByNameIncludingInactiveAsync(
            string name,
            int? excludedCategoryId = null,
            CancellationToken cancellationToken = default)
    {
        var normalizedName =
            NormalizeName(name);

        var query = _context.Categories
            .IgnoreQueryFilters()
            .Where(x =>
                x.Name.Trim().ToLower() ==
                normalizedName);

        if (excludedCategoryId.HasValue)
        {
            query = query.Where(x =>
                x.CategoryId !=
                excludedCategoryId.Value);
        }

        return query.FirstOrDefaultAsync(cancellationToken);
    }

    private static string NormalizeName(string name)
    {
        return name.Trim().ToLowerInvariant();
    }
}