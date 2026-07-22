using System.Text.Json;
using SalesERP.Api.Extensions;
using SalesERP.Shared.Authorization;
using SalesERP.Shared.Serialization;
using SalesERP.Shared.Utilities;

namespace SalesERP.Api.Tests.Unit;

public sealed class SerializationPermissionUtilityTests
{
    [Theory]
    [InlineData("0532 123 45 67", "5321234567")]
    [InlineData("+90 (532) 123 45 67", "5321234567")]
    [InlineData("5321234567", "5321234567")]
    [InlineData(null, null)]
    public void PhoneNormalize_HandlesSupportedFormats(string? value, string? expected) =>
        PhoneNumberUtility.Normalize(value).Should().Be(expected);

    [Theory]
    [InlineData("05321234567", true)]
    [InlineData("+905321234567", true)]
    [InlineData("02121234567", false)]
    [InlineData("532123", false)]
    public void PhoneValidation_OnlyAcceptsTurkishMobile(string value, bool expected) =>
        PhoneNumberUtility.IsValid(value).Should().Be(expected);

    [Fact]
    public void PhoneFormat_ReturnsDisplaySafeValue()
    {
        PhoneNumberUtility.Format("5321234567").Should().Be("0 (532) 123 45 67");
        PhoneNumberUtility.Format(null).Should().Be("Belirtilmedi");
    }

    [Fact]
    public void TrimConverter_TrimsAndConvertsWhitespaceToNull()
    {
        var options = new JsonSerializerOptions(); options.Converters.Add(new TrimStringJsonConverter());
        JsonSerializer.Deserialize<string>("\"  metin  \"", options).Should().Be("metin");
        JsonSerializer.Deserialize<string>("\"   \"", options).Should().BeNull();
    }

    [Fact]
    public void DateConverters_AlwaysReadAndWriteUtc()
    {
        var options = new JsonSerializerOptions();
        options.Converters.Add(new UniversalDateTimeConverter());
        options.Converters.Add(new UniversalNullableDateTimeConverter());
        var value = JsonSerializer.Deserialize<DateTime>("\"2026-07-22T10:00:00\"", options);
        value.Kind.Should().Be(DateTimeKind.Utc);
        JsonSerializer.Serialize(value, options).Should().EndWith("Z\"");
        JsonSerializer.Deserialize<DateTime?>("null", options).Should().BeNull();
    }

    [Theory]
    [InlineData("OrderDetail.Create", true)]
    [InlineData("StockMovement.Delete", true)]
    [InlineData("Product.Read", false)]
    [InlineData("", false)]
    public void PermissionVisibility_HidesOnlyTechnicalPermissions(string permission, bool hidden)
    {
        PermissionManagementRules.IsHidden(permission).Should().Be(hidden);
        PermissionManagementRules.IsVisible(permission).Should().Be(!string.IsNullOrWhiteSpace(permission) && !hidden);
    }

    [Fact]
    public void FieldSalesTechnicalPermissionSet_ContainsRequiredReadsAndOrderCreate()
    {
        PermissionManagementRules.FieldSalesRequiredPermissions.Should().Contain(new[]
        {
            AppPermissions.Category.Read, AppPermissions.Product.Read,
            AppPermissions.Customer.Read, AppPermissions.Order.Create
        });
    }
}
