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

public sealed class UpdateDtoValidatorTests
{
    [Fact] public void Category_ValidAndInvalidId() => CheckId(new UpdateCategoryValidator(Mock.Of<ICategoryDal>()), Category(), x => x.CategoryId = 0);
    [Fact] public void Customer_ValidAndInvalidId() => CheckId(new UpdateCustomerValidator(Mock.Of<ICustomerDal>()), Customer(), x => x.CustomerId = 0);
    [Fact] public void Product_ValidAndInvalidId() => CheckId(new UpdateProductValidator(), Product(), x => x.ProductId = 0);
    [Fact] public void ProductEntry_ValidAndInvalidId() => CheckId(new UpdateProductEntryValidator(), ProductEntry(), x => x.ProductEntryId = 0);
    [Fact] public void Order_ValidAndInvalidId() => CheckId(new UpdateOrderValidator(), Order(), x => x.OrderId = 0);
    [Fact] public void OrderDetail_ValidAndInvalidId() => CheckId(new UpdateOrderDetailValidator(), OrderDetail(), x => x.OrderDetailId = 0);
    [Fact] public void Invoice_ValidAndInvalidId() => CheckId(new UpdateInvoiceValidator(), Invoice(), x => x.InvoiceId = 0);
    [Fact] public void Payment_ValidAndInvalidId() => CheckId(new UpdatePaymentValidators(), Payment(), x => x.PaymentId = 0);
    [Fact] public void Installment_ValidAndInvalidId() => CheckId(new UpdateInstallmentValidator(), Installment(), x => x.InstallmentId = 0);
    [Fact] public void StockMovement_ValidAndInvalidId() => CheckId(new UpdateStockMovementValidator(), Movement(), x => x.StockMovementId = 0);
    [Fact] public void Role_ValidAndInvalidId() => CheckId(new UpdateRoleValidator(), Role(), x => x.Id = 0);
    [Fact] public void User_ValidAndInvalidId() => CheckId(new UpdateUserValidator(), User(), x => x.Id = 0);

    [Fact]
    public void EveryUpdateValidator_RequiresStatus()
    {
        new UpdateCategoryValidator(Mock.Of<ICategoryDal>()).Validate(Change(Category(), x => x.Status = null)).IsValid.Should().BeFalse();
        new UpdateCustomerValidator(Mock.Of<ICustomerDal>()).Validate(Change(Customer(), x => x.Status = null)).IsValid.Should().BeFalse();
        new UpdateProductValidator().Validate(Change(Product(), x => x.Status = null)).IsValid.Should().BeFalse();
        new UpdateProductEntryValidator().Validate(Change(ProductEntry(), x => x.Status = null)).IsValid.Should().BeFalse();
        new UpdateOrderValidator().Validate(Change(Order(), x => x.Status = null)).IsValid.Should().BeFalse();
        new UpdateOrderDetailValidator().Validate(Change(OrderDetail(), x => x.Status = null)).IsValid.Should().BeFalse();
        new UpdateInvoiceValidator().Validate(Change(Invoice(), x => x.Status = null)).IsValid.Should().BeFalse();
        new UpdatePaymentValidators().Validate(Change(Payment(), x => x.Status = null)).IsValid.Should().BeFalse();
        new UpdateInstallmentValidator().Validate(Change(Installment(), x => x.Status = null)).IsValid.Should().BeFalse();
        new UpdateStockMovementValidator().Validate(Change(Movement(), x => x.Status = null)).IsValid.Should().BeFalse();
        new UpdateRoleValidator().Validate(Change(Role(), x => x.Status = null)).IsValid.Should().BeFalse();
        new UpdateUserValidator().Validate(Change(User(), x => x.Status = null)).IsValid.Should().BeFalse();
    }

    [Fact]
    public void OptionalUserPassword_WhenProvided_MustRemainStrong()
    {
        new UpdateUserValidator().Validate(Change(User(), x => x.Password = null)).IsValid.Should().BeTrue();
        new UpdateUserValidator().Validate(Change(User(), x => x.Password = "weak")).IsValid.Should().BeFalse();
    }

    private static void CheckId<T>(FluentValidation.IValidator<T> validator, T valid, Action<T> invalidate)
    {
        validator.Validate(valid).IsValid.Should().BeTrue(typeof(T).Name);
        invalidate(valid);
        validator.Validate(valid).IsValid.Should().BeFalse(typeof(T).Name);
    }

    private static T Change<T>(T value, Action<T> action) { action(value); return value; }
    private static UpdateCategoryDto Category() => new() { CategoryId = 1, Name = "Kategori", Status = true };
    private static UpdateCustomerDto Customer() => new() { CustomerId = 1, Name = "Musteri", Phone = "05321234567", Address = "Adres", City = "Ankara", District = "Cankaya", CustomerType = CustomerTypeEnum.Other, Status = true };
    private static UpdateProductDto Product() => new() { ProductId = 1, Name = "Urun", Price = 10, CategoryId = 1, Status = true };
    private static UpdateProductEntryDto ProductEntry() => new() { ProductEntryId = 1, ProductId = 1, Quantity = 2, EntryDate = DateTime.UtcNow, PurchasePrice = 4, SupplierName = "Firma", Status = true };
    private static UpdateOrderDto Order() => new() { OrderId = 1, CustomerId = 1, UserId = 1, OrderDate = DateTime.UtcNow, TotalAmount = 10, OrderStatus = "Pending", DeliveryAddress = "Adres", Description = "Aciklama", Status = true };
    private static UpdateOrderDetailDto OrderDetail() => new() { OrderDetailId = 1, OrderId = 1, ProductId = 1, Quantity = 1, UnitPrice = 10, TotalPrice = 10, Status = true };
    private static UpdateInvoiceDto Invoice() => new() { InvoiceId = 1, OrderId = 1, InvoiceNumber = "INV-1", Date = DateTime.UtcNow, TotalAmount = 118, TaxAmount = 18, NetAmount = 100, InvoiceStatus = "Open", Status = true };
    private static UpdatePaymentDto Payment() => new() { PaymentId = 1, InvoiceId = 1, PaymentDate = DateTime.UtcNow, Amount = 10, PaymentType = "Nakit", Description = "Odeme", Status = true };
    private static UpdateInstallmentDto Installment() => new() { InstallmentId = 1, InvoiceId = 1, InstallmentNumber = 1, Amount = 10, DueDate = DateTime.UtcNow.AddDays(1), Status = true };
    private static UpdateStockMovementDto Movement() => new() { StockMovementId = 1, ProductId = 1, MovementType = "StockEntry", Quantity = 1, Date = DateTime.UtcNow, Description = "Giris", Status = true };
    private static UpdateRoleDto Role() => new() { Id = 1, Name = "Manager", Status = true };
    private static UpdateUserDto User() => new() { Id = 1, Name = "Ahmet", Surname = "Yilmaz", UserName = "ahmet", Email = "a@b.com", PhoneNumber = "05321234567", RoleName = "Admin", Status = true };
}
