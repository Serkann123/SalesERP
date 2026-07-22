using Moq;
using SalesERP.Business.Abstract;
using SalesERP.Business.Concrete;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Tests.Unit;

public sealed class CategoryManagerTests
{
    private readonly Mock<ICategoryDal> _dal = new();

    [Fact]
    public async Task CanDeactivate_WhenActiveProductExists_ReturnsFalse()
    {
        _dal.Setup(x => x.HasActiveProductsAsync(4, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        (await new CategoryManager(_dal.Object).TCanDeactivateAsync(4)).Should().BeFalse();
    }

    [Fact]
    public async Task DeleteIfUnused_WhenUsed_DoesNotDelete()
    {
        var category = new Category { CategoryId = 4, Name = "Test", Status = true };
        _dal.Setup(x => x.HasActiveProductsAsync(4, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var result = await new CategoryManager(_dal.Object).TDeleteIfUnusedAsync(category);
        result.Should().BeFalse();
        _dal.Verify(x => x.DeleteAsync(It.IsAny<Category>()), Times.Never);
    }

    [Fact]
    public async Task DeleteIfUnused_WhenUnused_SoftDeletes()
    {
        var category = new Category { CategoryId = 4, Name = "Test", Status = true };
        _dal.Setup(x => x.HasActiveProductsAsync(4, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var result = await new CategoryManager(_dal.Object).TDeleteIfUnusedAsync(category);
        result.Should().BeTrue();
        _dal.Verify(x => x.DeleteAsync(category), Times.Once);
    }
}
