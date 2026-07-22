using Microsoft.EntityFrameworkCore;
using SalesERP.DataAccess.Concrete;
using SalesERP.DataAccess.Repositories;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Tests.Database;

public sealed class GenericRepositoryTests
{
    [Fact]
    public async Task GetAll_ReturnsOnlyActiveRecords_InPrimaryKeyOrder()
    {
        await using var db = CreateContext();
        db.Categories.AddRange(
            new Category { CategoryId = 9003, Name = "C", Status = true },
            new Category { CategoryId = 9001, Name = "A", Status = true },
            new Category { CategoryId = 9002, Name = "B", Status = false });
        await db.SaveChangesAsync();

        var result = await new GenericRepository<Category>(db).GetAllAsync();

        result.Where(x => x.CategoryId >= 9000).Select(x => x.CategoryId).Should().Equal(9001, 9003);
        result.Should().NotContain(x => x.CategoryId == 9002);
    }

    [Fact]
    public async Task GetById_InactiveRecord_IsHidden()
    {
        await using var db = CreateContext();
        db.Categories.Add(new Category { CategoryId = 9010, Name = "Pasif", Status = false });
        await db.SaveChangesAsync();
        (await new GenericRepository<Category>(db).GetByIdAsync(9010)).Should().BeNull();
    }

    [Fact]
    public async Task Delete_IsSoftDelete_AndRowStillExists()
    {
        await using var db = CreateContext();
        var item = new Category { CategoryId = 9020, Name = "Sil", Status = true };
        db.Categories.Add(item);
        await db.SaveChangesAsync();

        await new GenericRepository<Category>(db).DeleteAsync(item);

        item.Status.Should().BeFalse();
        (await db.Categories.FindAsync(9020)).Should().NotBeNull();
    }

    [Fact]
    public async Task GetQueryable_AppliesIncludesAndActiveFilter()
    {
        await using var db = CreateContext();
        var category = new Category { CategoryId = 9030, Name = "Kat", Status = true };
        db.Categories.Add(category);
        db.Products.AddRange(
            new Product { ProductId = 9031, Name = "Aktif", Price = 5, CategoryId = 9030, Status = true },
            new Product { ProductId = 9032, Name = "Pasif", Price = 5, CategoryId = 9030, Status = false });
        await db.SaveChangesAsync();

        var result = await new GenericRepository<Product>(db).GetQueryable(x => x.Category)
            .Where(x => x.ProductId >= 9030).ToListAsync();

        result.Should().ContainSingle(x => x.ProductId == 9031);
        result.Single().Category.Name.Should().Be("Kat");
    }

    private static SalesERPContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<SalesERPContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()).Options;
        return new SalesERPContext(options);
    }
}
