using Moq;
using SalesERP.Business.Abstract;
using SalesERP.Business.Validators.CategoryValidators;
using SalesERP.Business.Validators.CustomerValidators;
using SalesERP.Business.Validators.InstallmentValidators;
using SalesERP.Business.Validators.InvoiceValidators;
using SalesERP.Business.Validators.OrderDetailValidators;
using SalesERP.Business.Validators.OrderValidators;
using SalesERP.Business.Validators.PaymentValidators;
using SalesERP.Business.Validators.ProductEntryValidators;
using SalesERP.Business.Validators.ProductValidators;
using SalesERP.Business.Validators.RoleValidators;
using SalesERP.Business.Validators.StockMovementValidators;
using SalesERP.Business.Validators.UserValidators;
using SalesERP.DTO.CategoryDto;
using SalesERP.DTO.CustomerDto;
using SalesERP.DTO.InstallmentDto;
using SalesERP.DTO.InvoiceDto;
using SalesERP.DTO.OrderDetailDto;
using SalesERP.DTO.OrderDto;
using SalesERP.DTO.PaymentDto;
using SalesERP.DTO.ProductDto;
using SalesERP.DTO.ProductEntryDto;
using SalesERP.DTO.RolesDto;
using SalesERP.DTO.StockMovementDto;
using SalesERP.DTO.UserDto;
using SalesERP.Entity.Enum;

namespace SalesERP.Api.Tests.Validation;

public sealed class CreateDtoValidatorTests
{
    [Fact]
    public void Category_RejectsEmptyShortLongAndHtmlNames()
    {
        var validator = new CreateCategoryValidator(Mock.Of<ICategoryDal>());
        foreach (var name in new[] { "", "A", new string('A', 51), "<b>Elektronik</b>" })
            validator.Validate(new CreateCategoryDto { Name = name }).IsValid.Should().BeFalse(name);
    }

    [Fact]
    public void Category_AcceptsValidOptionalDescription()
    {
        new CreateCategoryValidator(Mock.Of<ICategoryDal>()).Validate(
            new CreateCategoryDto { Name = "Elektronik", Description = null }).IsValid.Should().BeTrue();
    }

    [Fact]
    public void Customer_RejectsRequiredFieldsAndHtml()
    {
        var validator = new CreateCustomerValidator(Mock.Of<ICustomerDal>());
        validator.Validate(new CreateCustomerDto()).IsValid.Should().BeFalse();
        validator.Validate(Change(ValidCustomer(), x => x.Name = "<script>alert(1)</script>")).IsValid.Should().BeFalse();
    }

    [Fact]
    public void Customer_AcceptsValidInput() =>
        new CreateCustomerValidator(Mock.Of<ICustomerDal>()).Validate(ValidCustomer()).IsValid.Should().BeTrue();

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Product_RejectsNonPositivePrice(decimal price) =>
        new CreateProductValidator().Validate(Change(ValidProduct(), x => x.Price = price)).IsValid.Should().BeFalse();

    [Fact]
    public void Product_ImageIsOptional_ButLengthIsLimited()
    {
        var validator = new CreateProductValidator();
        validator.Validate(Change(ValidProduct(), x => x.ImageUrl = null)).IsValid.Should().BeTrue();
        validator.Validate(Change(ValidProduct(), x => x.ImageUrl = new string('x', 501))).IsValid.Should().BeFalse();
    }

    [Fact]
    public void ProductEntry_RejectsZeroQuantityAndPrice()
    {
        var validator = new CreateProductEntryValidator();
        validator.Validate(Change(ValidProductEntry(), x => x.Quantity = 0)).IsValid.Should().BeFalse();
        validator.Validate(Change(ValidProductEntry(), x => x.PurchasePrice = 0)).IsValid.Should().BeFalse();
    }

    [Fact]
    public void Order_RejectsHtmlAndNonPositiveAmount()
    {
        var validator = new CreateOrderValidator();
        validator.Validate(Change(ValidOrder(), x => x.Description = "<img>")).IsValid.Should().BeFalse();
        validator.Validate(Change(ValidOrder(), x => x.TotalAmount = -1)).IsValid.Should().BeFalse();
    }

    [Fact]
    public void OrderDetail_RejectsInvalidForeignKeysAndQuantity()
    {
        var validator = new CreateOrderDetailValidator();
        validator.Validate(new CreateOrderDetailDto()).IsValid.Should().BeFalse();
        validator.Validate(new CreateOrderDetailDto { OrderId = 1, ProductId = 2, Quantity = 1, UnitPrice = 5, TotalPrice = 5 }).IsValid.Should().BeTrue();
    }

    [Fact]
    public void Invoice_RejectsNegativeTaxAndEmptyNumber()
    {
        var validator = new CreateInvoiceValidator();
        validator.Validate(Change(ValidInvoice(), x => x.TaxAmount = -1)).IsValid.Should().BeFalse();
        validator.Validate(Change(ValidInvoice(), x => x.InvoiceNumber = "")).IsValid.Should().BeFalse();
    }

    [Fact]
    public void Payment_RejectsHtmlAndZeroAmount()
    {
        var validator = new CreatePaymentValidators();
        validator.Validate(Change(ValidPayment(), x => x.Description = "<b>x</b>")).IsValid.Should().BeFalse();
        validator.Validate(Change(ValidPayment(), x => x.Amount = 0)).IsValid.Should().BeFalse();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(121)]
    public void Installment_RejectsNumberOutsideOneTo120(int number) =>
        new CreateInstallmentValidator().Validate(Change(ValidInstallment(), x => x.InstallmentNumber = number)).IsValid.Should().BeFalse();

    [Fact]
    public void StockMovement_RejectsNegativeQuantityAndHtml()
    {
        var validator = new CreateStockMovementValidator();
        validator.Validate(Change(ValidMovement(), x => x.Quantity = -2)).IsValid.Should().BeFalse();
        validator.Validate(Change(ValidMovement(), x => x.Description = "<svg>")).IsValid.Should().BeFalse();
    }

    [Fact]
    public void Role_RejectsHtmlAndTooShortName()
    {
        var validator = new CreateRoleValidator();
        validator.Validate(new CreateRoleDto { Name = "A" }).IsValid.Should().BeFalse();
        validator.Validate(new CreateRoleDto { Name = "<b>Admin</b>" }).IsValid.Should().BeFalse();
    }

    [Theory]
    [InlineData("weak")]
    [InlineData("NoDigit!")]
    [InlineData("noupper1!")]
    [InlineData("NOLOWER1!")]
    [InlineData("NoSpecial1")]
    public void User_RejectsWeakPasswords(string password) =>
        new CreateUserValidator().Validate(Change(ValidUser(), x => x.Password = password)).IsValid.Should().BeFalse();

    [Fact]
    public void User_AcceptsStrongPasswordAndTurkishPhone() =>
        new CreateUserValidator().Validate(ValidUser()).IsValid.Should().BeTrue();

    [Fact]
    public void EveryTextValidator_RejectsBasicXssPayloads()
    {
        var payload = "<script>alert('x')</script>";
        new CreateCategoryValidator(Mock.Of<ICategoryDal>()).Validate(new CreateCategoryDto { Name = payload }).IsValid.Should().BeFalse();
        new CreateProductValidator().Validate(Change(ValidProduct(), x => x.Description = payload)).IsValid.Should().BeFalse();
        new CreateOrderValidator().Validate(Change(ValidOrder(), x => x.DeliveryAddress = payload)).IsValid.Should().BeFalse();
        new CreatePaymentValidators().Validate(Change(ValidPayment(), x => x.PaymentType = payload)).IsValid.Should().BeFalse();
    }

    private static CreateCustomerDto ValidCustomer() => new() { Name = "Test Musteri", Phone = "05321234567", Address = "Test adres", City = "Ankara", District = "Cankaya", CustomerType = CustomerTypeEnum.Other };
    private static CreateProductDto ValidProduct() => new() { Name = "Kalem", Price = 10, CategoryId = 1, Description = "Mavi kalem" };
    private static CreateProductEntryDto ValidProductEntry() => new() { ProductId = 1, Quantity = 5, PurchasePrice = 4, EntryDate = DateTime.UtcNow, SupplierName = "Tedarikci" };
    private static CreateOrderDto ValidOrder() => new() { CustomerId = 1, UserId = 1, OrderDate = DateTime.UtcNow, TotalAmount = 10, OrderStatus = "Pending", DeliveryAddress = "Adres", Description = "Aciklama" };
    private static CreateInvoiceDto ValidInvoice() => new() { OrderId = 1, InvoiceNumber = "INV-1", Date = DateTime.UtcNow, TotalAmount = 118, TaxAmount = 18, NetAmount = 100, InvoiceStatus = "Open" };
    private static CreatePaymentDto ValidPayment() => new() { InvoiceId = 1, PaymentDate = DateTime.UtcNow, Amount = 10, PaymentType = "Nakit", Description = "Odeme" };
    private static CreateInstallmentDto ValidInstallment() => new() { InvoiceId = 1, InstallmentNumber = 1, Amount = 10, DueDate = DateTime.UtcNow.AddDays(30) };
    private static CreateStockMovementDto ValidMovement() => new() { ProductId = 1, MovementType = "StockEntry", Quantity = 1, Date = DateTime.UtcNow, Description = "Giris" };
    private static CreateUserDto ValidUser() => new() { Name = "Ahmet", Surname = "Yilmaz", UserName = "ahmet", RoleName = "Admin", Email = "a@b.com", PhoneNumber = "05321234567", Password = "Strong1!" };
    private static T Change<T>(T value, Action<T> change) { change(value); return value; }
}
