using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SalesERP.DataAccess.Concrete;
using SalesERP.DTO.RestoreDto;
using SalesERP.Entity.Concrete;
using SalesERP.Entity.Enum;
using SalesERP.Shared.Authorization;
using System.Globalization;

namespace SalesERP.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Policy = AppPermissions.Restore.Manage)]
public sealed class RestoreController : ControllerBase
{
    private readonly SalesERPContext _context;

    public RestoreController(SalesERPContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<InactiveRecordDto>>> GetInactive(
        CancellationToken cancellationToken)
    {
        var records = new List<InactiveRecordDto>();

        records.AddRange(await _context.Categories.IgnoreQueryFilters()
            .Where(x => !x.Status).OrderBy(x => x.Name)
            .Select(x => new InactiveRecordDto { EntityType = "Category", Id = x.CategoryId, Title = x.Name, Detail = x.Description })
            .ToListAsync(cancellationToken));

        records.AddRange(await _context.Products.IgnoreQueryFilters()
            .Where(x => !x.Status).OrderBy(x => x.Name)
            .Select(x => new InactiveRecordDto { EntityType = "Product", Id = x.ProductId, Title = x.Name, Detail = x.Category.Name })
            .ToListAsync(cancellationToken));

        records.AddRange(await _context.Customers.IgnoreQueryFilters()
            .Where(x => !x.Status).OrderBy(x => x.Name)
            .Select(x => new InactiveRecordDto { EntityType = "Customer", Id = x.CustomerId, Title = x.Name, Detail = x.Phone })
            .ToListAsync(cancellationToken));

        records.AddRange(await _context.Users.IgnoreQueryFilters()
            .Where(x => !x.Status).OrderBy(x => x.UserName)
            .Select(x => new InactiveRecordDto { EntityType = "User", Id = x.Id, Title = x.UserName ?? "Kullanıcı", Detail = x.Email })
            .ToListAsync(cancellationToken));

        records.AddRange(await _context.Roles.IgnoreQueryFilters()
            .Where(x => !x.Status).OrderBy(x => x.Name)
            .Select(x => new InactiveRecordDto { EntityType = "Role", Id = x.Id, Title = x.Name ?? "Rol", Detail = x.Description })
            .ToListAsync(cancellationToken));

        records.AddRange(await _context.ProductEntries.IgnoreQueryFilters()
            .Where(x => !x.Status).OrderByDescending(x => x.EntryDate)
            .Select(x => new InactiveRecordDto { EntityType = "ProductEntry", Id = x.ProductEntryId,
                Title = "Stok kabul #" + x.ProductEntryId, Detail = x.Product.Name + " · " + x.Quantity + " adet" })
            .ToListAsync(cancellationToken));

        records.AddRange(await _context.Installments.IgnoreQueryFilters()
            .Where(x => !x.Status).OrderByDescending(x => x.DueDate)
            .Select(x => new InactiveRecordDto { EntityType = "Installment", Id = x.InstallmentId,
                Title = "Taksit #" + x.InstallmentId, Detail = "Fatura: " + x.Invoice.InvoiceNumber })
            .ToListAsync(cancellationToken));

        records.AddRange(await _context.Payments.IgnoreQueryFilters()
            .Where(x => !x.Status).OrderByDescending(x => x.PaymentDate)
            .Select(x => new InactiveRecordDto { EntityType = "Payment", Id = x.PaymentId,
                Title = "Ödeme #" + x.PaymentId, Detail = "Fatura: " + x.Invoice.InvoiceNumber })
            .ToListAsync(cancellationToken));

        records.AddRange(await _context.Invoices.IgnoreQueryFilters()
            .Where(x => !x.Status).OrderByDescending(x => x.Date)
            .Select(x => new InactiveRecordDto { EntityType = "Invoice", Id = x.InvoiceId,
                Title = x.InvoiceNumber, Detail = "Sipariş #" + x.OrderId })
            .ToListAsync(cancellationToken));

        return Ok(records);
    }

    [HttpPost("{entityType}/{id:int}")]
    public async Task<IActionResult> Restore(
        string entityType,
        int id,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
            return BadRequest(new { message = "Geçersiz kayıt bilgisi." });

        try
        {
            return entityType.Trim().ToLowerInvariant() switch
            {
                "category" => await RestoreCategory(id, cancellationToken),
                "product" => await RestoreProduct(id, cancellationToken),
                "customer" => await RestoreCustomer(id, cancellationToken),
                "user" => await RestoreUser(id, cancellationToken),
                "role" => await RestoreRole(id, cancellationToken),
                "productentry" => await RestoreProductEntry(id, cancellationToken),
                "installment" => await RestoreChild<Installment>(x => x.InstallmentId == id,
                    x => _context.Invoices.IgnoreQueryFilters().AnyAsync(i => i.InvoiceId == x.InvoiceId && i.Status, cancellationToken),
                    "Bağlı fatura pasif olduğu için taksit aktifleştirilemez.", cancellationToken),
                "payment" => await RestoreChild<Payment>(x => x.PaymentId == id,
                    x => _context.Invoices.IgnoreQueryFilters().AnyAsync(i => i.InvoiceId == x.InvoiceId && i.Status, cancellationToken),
                    "Bağlı fatura pasif olduğu için ödeme aktifleştirilemez.", cancellationToken),
                "invoice" => await RestoreChild<Invoice>(x => x.InvoiceId == id,
                    x => _context.Orders.IgnoreQueryFilters().AnyAsync(o => o.OrderId == x.OrderId && o.Status, cancellationToken),
                    "Bağlı sipariş pasif olduğu için fatura aktifleştirilemez.", cancellationToken),
                _ => BadRequest(new { message = "Desteklenmeyen kayıt türü." })
            };
        }
        catch (DbUpdateException)
        {
            return Conflict(new
            {
                message = "Kayıt başka bir aktif kayıtla çakıştığı için aktifleştirilemedi."
            });
        }
    }

    private async Task<IActionResult> RestoreCategory(int id, CancellationToken token)
    {
        var item = await _context.Categories.IgnoreQueryFilters()
            .SingleOrDefaultAsync(x => x.CategoryId == id && !x.Status, token);

        if (item is null)
            return NotFound(new { message = "Pasif kategori bulunamadı." });

        var activeNames = await _context.Categories.IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x => x.CategoryId != id && x.Status)
            .Select(x => x.Name.Trim())
            .ToListAsync(token);

        var comparer = StringComparer.Create(
            CultureInfo.GetCultureInfo("tr-TR"), true);

        if (activeNames.Any(name => comparer.Equals(name, item.Name.Trim())))
            return Conflict(new
            {
                message = "Bu kategori adı başka bir aktif kategoride kullanılıyor."
            });

        item.Status = true;
        await _context.SaveChangesAsync(token);

        return Ok(new { message = "Kategori yeniden aktifleştirildi." });
    }

    private async Task<IActionResult> RestoreCustomer(int id, CancellationToken token)
    {
        var item = await _context.Customers.IgnoreQueryFilters()
            .SingleOrDefaultAsync(x => x.CustomerId == id && !x.Status, token);
        if (item is null) return NotFound(new { message = "Pasif müşteri bulunamadı." });
        if (await _context.Customers.IgnoreQueryFilters().AnyAsync(
                x => x.CustomerId != id && x.Status && x.Phone == item.Phone, token))
            return Conflict(new { message = "Bu telefon numarası başka bir aktif müşteride kullanılıyor." });
        item.Status = true;
        await _context.SaveChangesAsync(token);
        return Ok(new { message = "Müşteri yeniden aktifleştirildi." });
    }

    private async Task<IActionResult> RestoreUser(int id, CancellationToken token)
    {
        var item = await _context.Users.IgnoreQueryFilters()
            .SingleOrDefaultAsync(x => x.Id == id && !x.Status, token);
        if (item is null) return NotFound(new { message = "Pasif kullanıcı bulunamadı." });
        var conflict = await _context.Users.IgnoreQueryFilters().AnyAsync(x =>
            x.Id != id && x.Status &&
            (x.NormalizedUserName == item.NormalizedUserName ||
             (!string.IsNullOrEmpty(item.NormalizedEmail) && x.NormalizedEmail == item.NormalizedEmail)), token);
        if (conflict)
            return Conflict(new { message = "Bu kullanıcı adı veya e-posta başka bir aktif kullanıcıda kullanılıyor." });
        var hasActiveRole = await (
            from userRole in _context.UserRoles
            join role in _context.Roles.IgnoreQueryFilters()
                on userRole.RoleId equals role.Id
            where userRole.UserId == id && role.Status
            select role.Id).AnyAsync(token);
        if (!hasActiveRole)
            return Conflict(new { message = "Kullanıcının aktif bir rolü olmadığı için kullanıcı aktifleştirilemez." });
        item.Status = true;
        await _context.SaveChangesAsync(token);
        return Ok(new { message = "Kullanıcı yeniden aktifleştirildi." });
    }

    private async Task<IActionResult> RestoreRole(int id, CancellationToken token)
    {
        var item = await _context.Roles.IgnoreQueryFilters()
            .SingleOrDefaultAsync(x => x.Id == id && !x.Status, token);
        if (item is null) return NotFound(new { message = "Pasif rol bulunamadı." });
        if (await _context.Roles.IgnoreQueryFilters().AnyAsync(
                x => x.Id != id && x.Status && x.NormalizedName == item.NormalizedName, token))
            return Conflict(new { message = "Bu rol adı başka bir aktif rolde kullanılıyor." });
        item.Status = true;
        await _context.SaveChangesAsync(token);
        return Ok(new { message = "Rol yeniden aktifleştirildi." });
    }

    private async Task<IActionResult> RestoreProduct(int id, CancellationToken token)
    {
        var item = await _context.Products.IgnoreQueryFilters()
            .SingleOrDefaultAsync(x => x.ProductId == id && !x.Status, token);
        if (item is null) return NotFound(new { message = "Pasif ürün bulunamadı." });
        var categoryActive = await _context.Categories.IgnoreQueryFilters()
            .AnyAsync(x => x.CategoryId == item.CategoryId && x.Status, token);
        if (!categoryActive)
            return Conflict(new { message = "Ürünün kategorisi pasif olduğu için ürün aktifleştirilemez." });
        item.Status = true;
        await _context.SaveChangesAsync(token);
        return Ok(new { message = "Ürün yeniden aktifleştirildi." });
    }

    private async Task<IActionResult> RestoreProductEntry(int id, CancellationToken token)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(token);
        var entry = await _context.ProductEntries
            .FromSqlInterpolated($$"""
                SELECT *
                FROM product_entries
                WHERE product_entry_id = {{id}}
                  AND status = FALSE
                FOR UPDATE
                """)
            .IgnoreQueryFilters()
            .SingleOrDefaultAsync(token);
        if (entry is null) return NotFound(new { message = "Pasif stok kabul kaydı bulunamadı." });
        var affected = await _context.Products.IgnoreQueryFilters()
            .Where(x => x.ProductId == entry.ProductId && x.Status)
            .ExecuteUpdateAsync(setters => setters.SetProperty(
                x => x.StockQuantity, x => x.StockQuantity + entry.Quantity), token);
        if (affected != 1)
            return Conflict(new { message = "Bağlı ürün pasif veya bulunamadığı için stok kabul aktifleştirilemez." });
        entry.Status = true;
        _context.StockMovements.Add(new StockMovement
        {
            ProductId = entry.ProductId,
            ProductEntryId = entry.ProductEntryId,
            MovementType = StockMovementType.StockEntryCorrectionIncrease,
            Quantity = entry.Quantity,
            Date = DateTime.UtcNow,
            Description = $"Stok kabul #{entry.ProductEntryId} yeniden aktifleştirildi",
            Status = true
        });
        await _context.SaveChangesAsync(token);
        await transaction.CommitAsync(token);
        return Ok(new { message = "Stok kabul aktifleştirildi ve ürün stoğu güncellendi." });
    }

    private async Task<IActionResult> RestoreChild<TEntity>(
        System.Linq.Expressions.Expression<Func<TEntity, bool>> idPredicate,
        Func<TEntity, Task<bool>> parentIsActive,
        string parentError,
        CancellationToken token)
        where TEntity : class, SalesERP.Entity.Abstract.IDeletable
    {
        var item = await _context.Set<TEntity>().IgnoreQueryFilters()
            .SingleOrDefaultAsync(idPredicate, token);
        if (item is null || item.Status)
            return NotFound(new { message = "Pasif kayıt bulunamadı." });
        if (!await parentIsActive(item))
            return Conflict(new { message = parentError });
        item.Status = true;
        await _context.SaveChangesAsync(token);
        return Ok(new { message = "Kayıt yeniden aktifleştirildi." });
    }

}
