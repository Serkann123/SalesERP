using Moq;
using SalesERP.Business.Abstract;
using SalesERP.Business.Concrete;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Tests.Unit;

public sealed class GenericManagerTests
{
    private readonly Mock<IGenericDal<Category>> _dal = new();

    [Fact]
    public async Task Create_DelegatesExactlyOnce()
    {
        var entity = new Category { Name = "Test", Status = true };
        await new GenericManager<Category>(_dal.Object).TCreateAsync(entity);
        _dal.Verify(x => x.CreateAsync(entity), Times.Once);
    }

    [Fact]
    public async Task Update_DelegatesExactlyOnce()
    {
        var entity = new Category { CategoryId = 3, Name = "Test", Status = true };
        await new GenericManager<Category>(_dal.Object).TUpdateAsync(entity);
        _dal.Verify(x => x.UpdateAsync(entity), Times.Once);
    }

    [Fact]
    public async Task Delete_DelegatesExactlyOnce()
    {
        var entity = new Category { CategoryId = 3, Name = "Test", Status = true };
        await new GenericManager<Category>(_dal.Object).TDeleteAsync(entity);
        _dal.Verify(x => x.DeleteAsync(entity), Times.Once);
    }

    [Fact]
    public async Task GetById_ReturnsDalResult()
    {
        var entity = new Category { CategoryId = 8, Name = "Test", Status = true };
        _dal.Setup(x => x.GetByIdAsync(8)).ReturnsAsync(entity);
        var result = await new GenericManager<Category>(_dal.Object).TGetByIdAsync(8);
        result.Should().BeSameAs(entity);
    }
}
