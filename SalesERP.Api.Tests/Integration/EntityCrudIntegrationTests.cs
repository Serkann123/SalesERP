using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using SalesERP.Api.Tests.Infrastructure;
using SalesERP.DTO.CategoryDto;
using SalesERP.DTO.CustomerDto;
using SalesERP.DTO.InstallmentDto;
using SalesERP.DTO.InvoiceDto;
using SalesERP.DTO.PaymentDto;
using SalesERP.DTO.ProductDto;
using SalesERP.Entity.Enum;

namespace SalesERP.Api.Tests.Integration;

public sealed class EntityCrudIntegrationTests : IClassFixture<SalesErpApiFactory>
{
    private readonly SalesErpApiFactory _factory;
    private readonly HttpClient _client;
    public EntityCrudIntegrationTests(SalesErpApiFactory factory) { _factory = factory; _client = factory.CreateAuthenticatedClient(); }

    [Fact]
    public async Task Category_FullCrud_Filter_DuplicateAndSoftDeleteFlow()
    {
        var token = $"E2E-{Guid.NewGuid():N}";
        (await _client.PostAsJsonAsync("/api/Category", new CreateCategoryDto { Name = token, Description = "ilk" })).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/Category", new CreateCategoryDto { Name = token, Description = "duplicate" })).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var id = await _factory.ExecuteDbAsync(db => db.Categories.Where(x => x.Name == token).Select(x => x.CategoryId).SingleAsync());
        (await _client.GetAsync($"/api/Category/{id}")).StatusCode.Should().Be(HttpStatusCode.OK);
        var filtered = await _client.GetStringAsync($"/api/Category?filter=Name=*{token}&page=1&pageSize=10");
        filtered.Should().Contain(token);
        (await _client.PutAsJsonAsync("/api/Category", new UpdateCategoryDto { CategoryId = id, Name = token + "-UP", Description = "guncel", Status = true })).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.DeleteAsync($"/api/Category/{id}")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/Category/{id}")).StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await _client.PostAsJsonAsync("/api/Category", new CreateCategoryDto { Name = token + "-UP", Description = "restore" })).StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Customer_FullCrud_Normalization_DuplicateAndReactivationFlow()
    {
        var suffix = Random.Shared.Next(1000000, 9999999).ToString();
        var phone = "05" + suffix.PadRight(9, '1')[..9];
        var create = new CreateCustomerDto { Name = "E2E Musteri", Phone = Format(phone), Address = "Adres", City = "Ankara", District = "Cankaya", CustomerType = CustomerTypeEnum.Other };
        (await _client.PostAsJsonAsync("/api/Customer", create)).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.PostAsJsonAsync("/api/Customer", create)).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var id = await _factory.ExecuteDbAsync(db => db.Customers.Where(x => x.Phone == phone).Select(x => x.CustomerId).SingleAsync());
        (await _client.GetAsync($"/api/Customer/{id}")).StatusCode.Should().Be(HttpStatusCode.OK);
        var update = new UpdateCustomerDto { CustomerId = id, Name = "E2E Guncel", Phone = Format(phone), Address = "Yeni", City = "Istanbul", District = "Sisli", CustomerType = CustomerTypeEnum.Other, Status = true };
        (await _client.PutAsJsonAsync("/api/Customer", update)).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.DeleteAsync($"/api/Customer/{id}")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/Customer/{id}")).StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await _client.PostAsJsonAsync("/api/Customer", create)).StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Invoice_BaseCrud_SoftDeleteFlow()
    {
        var number = $"INV-E2E-{Guid.NewGuid():N}";
        var create = new CreateInvoiceDto { OrderId = 1, InvoiceNumber = number, Date = DateTime.UtcNow, TotalAmount = 118, TaxAmount = 18, NetAmount = 100, InvoiceStatus = "Open" };
        (await _client.PostAsJsonAsync("/api/Invoice", create)).StatusCode.Should().Be(HttpStatusCode.OK);
        var id = await _factory.ExecuteDbAsync(db => db.Invoices.Where(x => x.InvoiceNumber == number).Select(x => x.InvoiceId).SingleAsync());
        (await _client.GetAsync($"/api/Invoice/{id}")).StatusCode.Should().Be(HttpStatusCode.OK);
        var update = new UpdateInvoiceDto { InvoiceId = id, OrderId = 1, InvoiceNumber = number, Date = DateTime.UtcNow, TotalAmount = 236, TaxAmount = 36, NetAmount = 200, InvoiceStatus = "Paid", Status = true };
        (await _client.PutAsJsonAsync("/api/Invoice", update)).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.DeleteAsync($"/api/Invoice/{id}")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetAsync($"/api/Invoice/{id}")).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Product_CreateReadFilter_AndInvalidMutationFlow()
    {
        var name = $"E2E-Urun-{Guid.NewGuid():N}";
        var create = new CreateProductDto { Name = name, Price = 99.90m, CategoryId = 1, Description = "test", ImageUrl = null };
        (await _client.PostAsJsonAsync("/api/Product", create)).StatusCode.Should().Be(HttpStatusCode.OK);
        var id = await _factory.ExecuteDbAsync(db => db.Products.Where(x => x.Name == name).Select(x => x.ProductId).SingleAsync());
        (await _client.GetAsync($"/api/Product/{id}")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.GetStringAsync($"/api/Product?filter=Name=*{name}&page=1&pageSize=10")).Should().Contain(name);
        (await _client.PutAsJsonAsync("/api/Product", new UpdateProductDto { ProductId = 0, Name = name, Price = 1, CategoryId = 1, Status = true })).StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await _client.DeleteAsync("/api/Product/0")).StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Payment_BaseCrud_SoftDeleteFlow()
    {
        var marker = $"E2E-{Guid.NewGuid():N}";
        var create = new CreatePaymentDto { InvoiceId = 1, PaymentDate = DateTime.UtcNow, Amount = 50, PaymentType = "Nakit", Description = marker };
        (await _client.PostAsJsonAsync("/api/Payment", create)).StatusCode.Should().Be(HttpStatusCode.OK);
        var id = await _factory.ExecuteDbAsync(db => db.Payments.Where(x => x.Description == marker).Select(x => x.PaymentId).SingleAsync());
        (await _client.GetAsync($"/api/Payment/{id}")).StatusCode.Should().Be(HttpStatusCode.OK);
        var update = new UpdatePaymentDto { PaymentId = id, InvoiceId = 1, PaymentDate = DateTime.UtcNow, Amount = 75, PaymentType = "Kart", Description = marker, Status = true };
        (await _client.PutAsJsonAsync("/api/Payment", update)).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.DeleteAsync($"/api/Payment/{id}")).StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Installment_BaseCrud_SoftDeleteFlow()
    {
        var due = DateTime.UtcNow.Date.AddDays(Random.Shared.Next(100, 1000));
        var create = new CreateInstallmentDto { InvoiceId = 1, InstallmentNumber = 77, Amount = 55, DueDate = due, IsPaid = false };
        (await _client.PostAsJsonAsync("/api/Installment", create)).StatusCode.Should().Be(HttpStatusCode.OK);
        var id = await _factory.ExecuteDbAsync(db => db.Installments.Where(x => x.InstallmentNumber == 77 && x.DueDate == due).Select(x => x.InstallmentId).SingleAsync());
        (await _client.GetAsync($"/api/Installment/{id}")).StatusCode.Should().Be(HttpStatusCode.OK);
        var update = new UpdateInstallmentDto { InstallmentId = id, InvoiceId = 1, InstallmentNumber = 77, Amount = 60, DueDate = due, IsPaid = true, Status = true };
        (await _client.PutAsJsonAsync("/api/Installment", update)).StatusCode.Should().Be(HttpStatusCode.OK);
        (await _client.DeleteAsync($"/api/Installment/{id}")).StatusCode.Should().Be(HttpStatusCode.OK);
    }

    private static string Format(string digits) => $"{digits[..4]} {digits[4..7]} {digits[7..9]} {digits[9..]}";
}
