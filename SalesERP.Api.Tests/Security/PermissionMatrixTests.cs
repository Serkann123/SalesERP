using System.Reflection;
using Microsoft.AspNetCore.Authorization;
using SalesERP.Api.Controllers;
using SalesERP.Shared.Authorization;

namespace SalesERP.Api.Tests.Security;

public sealed class PermissionMatrixTests
{
    public static IEnumerable<object[]> CrudMatrix()
    {
        yield return Row(typeof(CategoryController), AppPermissions.Category.Read, AppPermissions.Category.Create, AppPermissions.Category.Update, AppPermissions.Category.Delete);
        yield return Row(typeof(CustomerController), AppPermissions.Customer.Read, AppPermissions.Customer.Create, AppPermissions.Customer.Update, AppPermissions.Customer.Delete);
        yield return Row(typeof(ProductController), AppPermissions.Product.Read, AppPermissions.Product.Create, AppPermissions.Product.Update, AppPermissions.Product.Delete);
        yield return Row(typeof(InvoiceController), AppPermissions.Invoice.Read, AppPermissions.Invoice.Create, AppPermissions.Invoice.Update, AppPermissions.Invoice.Delete);
        yield return Row(typeof(PaymentController), AppPermissions.Payment.Read, AppPermissions.Payment.Create, AppPermissions.Payment.Update, AppPermissions.Payment.Delete);
        yield return Row(typeof(InstallmentController), AppPermissions.Installment.Read, AppPermissions.Installment.Create, AppPermissions.Installment.Update, AppPermissions.Installment.Delete);
        yield return Row(typeof(ProductEntryController), AppPermissions.ProductEntry.Read, AppPermissions.ProductEntry.Create, AppPermissions.ProductEntry.Update, AppPermissions.ProductEntry.Delete);
    }

    [Theory]
    [MemberData(nameof(CrudMatrix))]
    public void CrudController_UsesCorrectLeastPrivilegePolicies(
        Type controller, string read, string create, string update, string delete)
    {
        Policy(controller, "GetAll").Should().Be(read);
        Policy(controller, "GetById").Should().Be(read);
        Policy(controller, "Create").Should().Be(create);
        Policy(controller, "Update").Should().Be(update);
        Policy(controller, "Delete").Should().Be(delete);
    }

    [Fact]
    public void RolePermissionEndpoints_AllRequireManagePermissions()
    {
        foreach (var method in new[] { "GetAllPermissions", "GetRolePermissions", "UpdateRolePermissions" })
            Policy(typeof(RolePermissionController), method).Should().Be(AppPermissions.Role.ManagePermissions);
    }

    [Fact]
    public void RestoreController_RequiresSingleRestorePermissionAtControllerLevel()
    {
        typeof(RestoreController).GetCustomAttribute<AuthorizeAttribute>()!.Policy
            .Should().Be(AppPermissions.Restore.Manage);
    }

    private static string? Policy(Type controller, string action) => controller.GetMethods()
        .Where(x => x.Name == action)
        .SelectMany(x => x.GetCustomAttributes<AuthorizeAttribute>(true))
        .Select(x => x.Policy).FirstOrDefault(x => x is not null);

    private static object[] Row(Type type, string read, string create, string update, string delete) =>
        new object[] { type, read, create, update, delete };
}
