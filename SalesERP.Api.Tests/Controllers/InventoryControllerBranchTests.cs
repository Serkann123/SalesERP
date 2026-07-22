using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SalesERP.Api.Controllers;
using SalesERP.Business.Abstract;
using SalesERP.DTO.InventoryDto;
using SalesERP.DTO.ProductEntryDto;

namespace SalesERP.Api.Tests.Controllers;

public sealed class InventoryControllerBranchTests
{
    [Theory]
    [InlineData("confirm", true, null, 200)]
    [InlineData("confirm", false, InventoryFailureKind.NotFound, 404)]
    [InlineData("confirm", false, InventoryFailureKind.Conflict, 409)]
    [InlineData("confirm", false, InventoryFailureKind.Validation, 400)]
    [InlineData("cancel", true, null, 200)]
    [InlineData("cancel", false, InventoryFailureKind.NotFound, 404)]
    [InlineData("cancel", false, InventoryFailureKind.Conflict, 409)]
    [InlineData("ship", true, null, 200)]
    [InlineData("ship", false, InventoryFailureKind.Conflict, 409)]
    [InlineData("deliver", true, null, 200)]
    [InlineData("deliver", false, InventoryFailureKind.Validation, 400)]
    public async Task OrderStateActions_MapBusinessResultToHttp(
        string action, bool success, InventoryFailureKind? kind, int expectedStatus)
    {
        var inventory = new Mock<IInventoryService>();
        var result = success
            ? InventoryOperationResult.Success("ok", 7)
            : InventoryOperationResult.Failure("error", kind!.Value);
        inventory.Setup(x => x.ConfirmOrderAsync(7, It.IsAny<CancellationToken>())).ReturnsAsync(result);
        inventory.Setup(x => x.CancelOrderAsync(7, It.IsAny<CancellationToken>())).ReturnsAsync(result);
        inventory.Setup(x => x.MarkOrderShippedAsync(7, It.IsAny<CancellationToken>())).ReturnsAsync(result);
        inventory.Setup(x => x.MarkOrderDeliveredAsync(7, It.IsAny<CancellationToken>())).ReturnsAsync(result);
        var controller = Prepare(new OrderController(Mock.Of<IOrderService>(), inventory.Object, Mock.Of<IMapper>()));

        var response = action switch
        {
            "confirm" => await controller.Confirm(7),
            "cancel" => await controller.Cancel(7),
            "ship" => await controller.Ship(7),
            _ => await controller.Deliver(7)
        };

        Status(response).Should().Be(expectedStatus);
    }

    [Theory]
    [InlineData("create", true, null, 200)]
    [InlineData("create", false, InventoryFailureKind.NotFound, 404)]
    [InlineData("create", false, InventoryFailureKind.Conflict, 409)]
    [InlineData("create", false, InventoryFailureKind.Validation, 400)]
    [InlineData("update", true, null, 200)]
    [InlineData("update", false, InventoryFailureKind.NotFound, 404)]
    [InlineData("update", false, InventoryFailureKind.Conflict, 409)]
    [InlineData("delete", true, null, 200)]
    [InlineData("delete", false, InventoryFailureKind.NotFound, 404)]
    [InlineData("delete", false, InventoryFailureKind.Conflict, 409)]
    public async Task ProductEntryActions_MapEveryFailureKind(
        string action, bool success, InventoryFailureKind? kind, int expectedStatus)
    {
        var inventory = new Mock<IInventoryService>();
        var result = success
            ? InventoryOperationResult.Success("ok", 9)
            : InventoryOperationResult.Failure("error", kind!.Value);
        inventory.Setup(x => x.ReceiveStockAsync(It.IsAny<CreateProductEntryDto>(), It.IsAny<CancellationToken>())).ReturnsAsync(result);
        inventory.Setup(x => x.UpdateStockEntryAsync(It.IsAny<UpdateProductEntryDto>(), It.IsAny<CancellationToken>())).ReturnsAsync(result);
        inventory.Setup(x => x.ReverseStockEntryAsync(9, It.IsAny<CancellationToken>())).ReturnsAsync(result);
        var controller = Prepare(new ProductEntryController(Mock.Of<IProductEntryService>(), inventory.Object, Mock.Of<IMapper>()));

        var response = action switch
        {
            "create" => await controller.Create(new CreateProductEntryDto()),
            "update" => await controller.Update(new UpdateProductEntryDto()),
            _ => await controller.Delete(9)
        };

        Status(response).Should().Be(expectedStatus);
    }

    private static T Prepare<T>(T controller) where T : ControllerBase
    {
        controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() };
        return controller;
    }

    private static int Status(IActionResult result) => result switch
    {
        ObjectResult value => value.StatusCode ?? 200,
        StatusCodeResult value => value.StatusCode,
        _ => throw new InvalidOperationException(result.GetType().Name)
    };
}
