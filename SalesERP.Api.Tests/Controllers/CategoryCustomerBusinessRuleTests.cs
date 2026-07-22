using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SalesERP.Api.Controllers;
using SalesERP.Business.Abstract;
using SalesERP.DTO.CategoryDto;
using SalesERP.DTO.CustomerDto;
using SalesERP.Entity.Concrete;
using SalesERP.Entity.Enum;

namespace SalesERP.Api.Tests.Controllers;

public sealed class CategoryCustomerBusinessRuleTests
{
    [Fact]
    public async Task CategoryCreate_ActiveDuplicate_ReturnsValidationProblem()
    {
        var dal = CategoryDal(new Category { CategoryId = 2, Name = "Ayni", Status = true });
        var result = await CategoryController(Mock.Of<ICategoryService>(), dal.Object).Create(new CreateCategoryDto { Name = "Ayni" });
        Status(result).Should().Be(400);
    }

    [Fact]
    public async Task CategoryCreate_InactiveDuplicate_ReactivatesInsteadOfInsert()
    {
        var inactive = new Category { CategoryId = 2, Name = "Eski", Status = false };
        var dal = CategoryDal(inactive);
        var service = new Mock<ICategoryService>();
        var result = await CategoryController(service.Object, dal.Object).Create(new CreateCategoryDto { Name = " Yeni ", Description = "D" });
        Status(result).Should().Be(200);
        inactive.Status.Should().BeTrue();
        inactive.Name.Should().Be("Yeni");
        service.Verify(x => x.TUpdateAsync(inactive), Times.Once);
        service.Verify(x => x.TCreateAsync(It.IsAny<Category>()), Times.Never);
    }

    [Fact]
    public async Task CategoryCreate_New_TrimsAndInserts()
    {
        var dal = CategoryDal(null);
        var service = new Mock<ICategoryService>();
        var mapper = new Mock<IMapper>();
        mapper.Setup(x => x.Map<Category>(It.IsAny<CreateCategoryDto>())).Returns((CreateCategoryDto x) => new Category { Name = x.Name, Status = true });
        var controller = Prepare(new CategoryController(service.Object, dal.Object, mapper.Object));
        var dto = new CreateCategoryDto { Name = " Yeni " };
        Status(await controller.Create(dto)).Should().Be(200);
        dto.Name.Should().Be("Yeni");
        service.Verify(x => x.TCreateAsync(It.Is<Category>(c => c.Name == "Yeni")), Times.Once);
    }

    [Fact]
    public async Task CategoryUpdate_Missing_Returns404()
    {
        var service = new Mock<ICategoryService>();
        service.Setup(x => x.TGetByIdAsync(99)).ReturnsAsync((Category)null!);
        Status(await CategoryController(service.Object, CategoryDal(null).Object)
            .Update(new UpdateCategoryDto { CategoryId = 99, Name = "Yeni", Status = true })).Should().Be(404);
    }

    [Fact]
    public async Task CategoryUpdate_DeactivateUsedCategory_Returns400()
    {
        var item = new Category { CategoryId = 5, Name = "Kat", Status = true };
        var service = new Mock<ICategoryService>();
        service.Setup(x => x.TGetByIdAsync(5)).ReturnsAsync(item);
        service.Setup(x => x.TCanDeactivateAsync(5, It.IsAny<CancellationToken>())).ReturnsAsync(false);
        Status(await CategoryController(service.Object, CategoryDal(null).Object)
            .Update(new UpdateCategoryDto { CategoryId = 5, Name = "Kat", Status = false })).Should().Be(400);
    }

    [Theory]
    [InlineData(true, 409)]
    [InlineData(false, 200)]
    public async Task CategoryDelete_RespectsActiveProductDependency(bool canDelete, int expected)
    {
        var item = new Category { CategoryId = 5, Name = "Kat", Status = true };
        var service = new Mock<ICategoryService>();
        service.Setup(x => x.TGetByIdAsync(5)).ReturnsAsync(item);
        service.Setup(x => x.TDeleteIfUnusedAsync(item, It.IsAny<CancellationToken>())).ReturnsAsync(!canDelete);
        Status(await CategoryController(service.Object, CategoryDal(null).Object).Delete(5)).Should().Be(expected);
    }

    [Fact]
    public async Task CustomerCreate_NormalizesPhoneAndTrimsFields()
    {
        var dal = CustomerDal(null);
        var service = new Mock<ICustomerService>();
        var mapper = new Mock<IMapper>();
        mapper.Setup(x => x.Map<Customer>(It.IsAny<CreateCustomerDto>())).Returns((CreateCustomerDto x) => new Customer { Name = x.Name, Phone = x.Phone, Address = x.Address, City = x.City, District = x.District, Status = true });
        var dto = CustomerCreate(); dto.Phone = "0 (532) 123 45 67"; dto.Name = " Test ";
        Status(await CustomerController(service.Object, dal.Object, mapper.Object).Create(dto)).Should().Be(200);
        dto.Phone.Should().Be("05321234567");
        dto.Name.Should().Be("Test");
    }

    [Fact]
    public async Task CustomerCreate_ActiveDuplicatePhone_Returns400()
    {
        var dal = CustomerDal(new Customer { CustomerId = 2, Phone = "05321234567", Status = true });
        Status(await CustomerController(Mock.Of<ICustomerService>(), dal.Object).Create(CustomerCreate())).Should().Be(400);
    }

    [Fact]
    public async Task CustomerCreate_InactiveDuplicate_Reactivates()
    {
        var inactive = new Customer { CustomerId = 2, Phone = "05321234567", Status = false };
        var service = new Mock<ICustomerService>();
        Status(await CustomerController(service.Object, CustomerDal(inactive).Object).Create(CustomerCreate())).Should().Be(200);
        inactive.Status.Should().BeTrue();
        service.Verify(x => x.TUpdateAsync(inactive), Times.Once);
    }

    [Fact]
    public async Task CustomerUpdate_DuplicateOtherCustomer_Returns400()
    {
        var current = new Customer { CustomerId = 1, Phone = "05000000000", Status = true };
        var service = new Mock<ICustomerService>();
        service.Setup(x => x.TGetByIdAsync(1)).ReturnsAsync(current);
        Status(await CustomerController(service.Object, CustomerDal(new Customer { CustomerId = 2, Phone = "05321234567", Status = true }).Object)
            .Update(CustomerUpdate())).Should().Be(400);
    }

    private static Mock<ICategoryDal> CategoryDal(Category? found)
    {
        var mock = new Mock<ICategoryDal>();
        mock.Setup(x => x.GetByNameIncludingInactiveAsync(It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<CancellationToken>())).ReturnsAsync(found);
        return mock;
    }

    private static Mock<ICustomerDal> CustomerDal(Customer? found)
    {
        var mock = new Mock<ICustomerDal>();
        mock.Setup(x => x.GetByPhoneIncludingInactiveAsync(It.IsAny<string>(), It.IsAny<int?>(), It.IsAny<CancellationToken>())).ReturnsAsync(found);
        return mock;
    }

    private static CategoryController CategoryController(ICategoryService service, ICategoryDal dal, IMapper? mapper = null) => Prepare(new CategoryController(service, dal, mapper ?? Mock.Of<IMapper>()));
    private static CustomerController CustomerController(ICustomerService service, ICustomerDal dal, IMapper? mapper = null) => Prepare(new CustomerController(service, dal, mapper ?? Mock.Of<IMapper>()));
    private static T Prepare<T>(T controller) where T : ControllerBase { controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }; return controller; }
    private static int Status(IActionResult result)
    {
        return result switch
        {
            ObjectResult { StatusCode: int statusCode }
                => statusCode,

            StatusCodeResult statusCodeResult
                => statusCodeResult.StatusCode,

            // ValidationProblem doðrudan controller testi sýrasýnda
            // bazen StatusCode alanýný boþ býrakabiliyor.
            // OkObjectResult zaten yukarýdaki ilk duruma girer.
            ObjectResult
                => StatusCodes.Status400BadRequest,

            _
                => StatusCodes.Status200OK
        };
    }
    private static CreateCustomerDto CustomerCreate() => new() { Name = "Test", Phone = "05321234567", Address = "Adres", City = "Ankara", District = "Cankaya", CustomerType = CustomerTypeEnum.Other };
    private static UpdateCustomerDto CustomerUpdate() => new() { CustomerId = 1, Name = "Test", Phone = "05321234567", Address = "Adres", City = "Ankara", District = "Cankaya", CustomerType = CustomerTypeEnum.Other, Status = true };
}
