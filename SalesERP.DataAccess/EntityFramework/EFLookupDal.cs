using Microsoft.EntityFrameworkCore;
using SalesERP.Business.Abstract;
using SalesERP.DataAccess.Concrete;
using SalesERP.DTO.LookupDto;

namespace SalesERP.DataAccess.EntityFramework;

public class EFLookupDal : ILookupDal
{
    private readonly SalesERPContext _context;

    public EFLookupDal(SalesERPContext context)
    {
        _context = context;
    }

    public async Task<List<LookupItemDto>> GetCategoriesAsync(
        CancellationToken cancellationToken = default)
    {
        var data = await _context.Categories
            .AsNoTracking()
            .Where(x => x.Status)
            .OrderBy(x => x.Name)
            .Select(x => new
            {
                x.CategoryId,
                x.Name
            })
            .ToListAsync(cancellationToken);

        return data.Select(x => new LookupItemDto
        {
            Value = x.CategoryId.ToString(),
            Text = x.Name
        }).ToList();
    }

    public async Task<List<LookupItemDto>> GetCustomersAsync(
        CancellationToken cancellationToken = default)
    {
        var data = await _context.Customers
            .AsNoTracking()
            .Where(x => x.Status)
            .OrderBy(x => x.Name)
            .Select(x => new
            {
                x.CustomerId,
                x.Name
            })
            .ToListAsync(cancellationToken);

        return data.Select(x => new LookupItemDto
        {
            Value = x.CustomerId.ToString(),
            Text = x.Name
        }).ToList();
    }

    public async Task<List<LookupItemDto>> GetUsersAsync(
        CancellationToken cancellationToken = default)
    {
        var data = await _context.Users
            .AsNoTracking()
            .Where(x => x.Status)
            .OrderBy(x => x.Name)
            .ThenBy(x => x.Surname)
            .Select(x => new
            {
                x.Id,
                x.Name,
                x.Surname
            })
            .ToListAsync(cancellationToken);

        return data.Select(x => new LookupItemDto
        {
            Value = x.Id.ToString(),
            Text = $"{x.Name} {x.Surname}"
        }).ToList();
    }

    public async Task<List<LookupItemDto>> GetInvoicesAsync(
        CancellationToken cancellationToken = default)
    {
        var data = await _context.Invoices
            .AsNoTracking()
            .Where(x => x.Status)
            .OrderByDescending(x => x.Date)
            .Select(x => new
            {
                x.InvoiceId,
                x.InvoiceNumber,
                x.TotalAmount
            })
            .ToListAsync(cancellationToken);

        return data.Select(x => new LookupItemDto
        {
            Value = x.InvoiceId.ToString(),
            Text = $"{x.InvoiceNumber} ({x.TotalAmount:N2} ₺)"
        }).ToList();
    }

    public async Task<List<LookupItemDto>> GetOrdersAsync(
        CancellationToken cancellationToken = default)
    {
        var data = await _context.Orders
            .AsNoTracking()
            .Where(x => x.Status)
            .OrderByDescending(x => x.OrderDate)
            .Select(x => x.OrderId)
            .ToListAsync(cancellationToken);

        return data.Select(id => new LookupItemDto
        {
            Value = id.ToString(),
            Text = $"#{id}"
        }).ToList();
    }

    public async Task<List<LookupItemDto>> GetProductsAsync(
        CancellationToken cancellationToken = default)
    {
        var data = await _context.Products
            .AsNoTracking()
            .Where(x => x.Status)
            .OrderBy(x => x.Name)
            .Select(x => new
            {
                x.ProductId,
                x.Name
            })
            .ToListAsync(cancellationToken);

        return data.Select(x => new LookupItemDto
        {
            Value = x.ProductId.ToString(),
            Text = x.Name
        }).ToList();
    }

    public async Task<List<LookupItemDto>> GetRolesAsync(
        CancellationToken cancellationToken = default)
    {
        var roleNames = await _context.Roles
            .AsNoTracking()
            .Where(x => x.Status && x.Name != null)
            .OrderBy(x => x.Name)
            .Select(x => x.Name!)
            .ToListAsync(cancellationToken);

        return roleNames.Select(name => new LookupItemDto
        {
            Value = name,
            Text = name
        }).ToList();
    }
}