using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SalesERP.Api.Controllers;
using SalesERP.Business.Abstract;
using SalesERP.DTO.InventoryDto;
using SalesERP.DTO.OrderDetailDto;
using SalesERP.DTO.OrderDto;
using SalesERP.DTO.StockMovementDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Tests.Controllers;

public sealed class ReadOnlyAndCheckoutControllerTests
{
    [Fact]
    public async Task Checkout_WithoutNumericUserClaim_Returns401()
    {
        var controller = Prepare(new OrderController(Mock.Of<IOrderService>(), Mock.Of<IInventoryService>(), Mock.Of<IMapper>()));
        (await controller.Checkout(new CreateSalesOrderDto())).Should().BeOfType<UnauthorizedObjectResult>();
    }

    [Theory]
    [InlineData(true, null, 200)]
    [InlineData(false, InventoryFailureKind.NotFound, 404)]
    [InlineData(false, InventoryFailureKind.Conflict, 409)]
    [InlineData(false, InventoryFailureKind.Validation, 400)]
    public async Task Checkout_WithUser_MapsEveryBusinessOutcome(bool success, InventoryFailureKind? kind, int status)
    {
        var inventory = new Mock<IInventoryService>();
        var result = success ? InventoryOperationResult.Success("ok", 5) : InventoryOperationResult.Failure("bad", kind!.Value);
        inventory.Setup(x => x.CreatePendingOrderAsync(It.IsAny<CreateSalesOrderDto>(), 42, It.IsAny<CancellationToken>())).ReturnsAsync(result);
        var controller = Prepare(new OrderController(Mock.Of<IOrderService>(), inventory.Object, Mock.Of<IMapper>()), 42);
        Status(await controller.Checkout(new CreateSalesOrderDto())).Should().Be(status);
    }

    [Theory]
    [InlineData(0, 400)]
    [InlineData(-1, 400)]
    [InlineData(99, 404)]
    public async Task Order_GetById_HandlesInvalidAndMissingIds(int id, int status)
    {
        var service = new Mock<IOrderService>();
        service.Setup(x => x.TGetByIdAsync(It.IsAny<int>())).ReturnsAsync((Order)null!);
        var controller = Prepare(new OrderController(service.Object, Mock.Of<IInventoryService>(), Mock.Of<IMapper>()));
        Status(await controller.GetById(id)).Should().Be(status);
    }

    [Fact]
    public async Task Order_GetById_MapsExistingEntity()
    {
        var service = new Mock<IOrderService>();
        var mapper = new Mock<IMapper>();
        service.Setup(x => x.TGetByIdAsync(3)).ReturnsAsync(new Order { OrderId = 3, Status = true });
        mapper.Setup(x => x.Map<GetOrderDto>(It.IsAny<Order>())).Returns(new GetOrderDto { OrderId = 3 });
        (await Prepare(new OrderController(service.Object, Mock.Of<IInventoryService>(), mapper.Object)).GetById(3))
            .Should().BeOfType<OkObjectResult>();
    }

    [Fact]
    public async Task OrderDetail_GetById_CoversBadMissingAndSuccess()
    {
        var service = new Mock<IOrderDetailService>();
        var mapper = new Mock<IMapper>();
        service.Setup(x => x.TGetByIdAsync(8)).ReturnsAsync(new OrderDetail { OrderDetailId = 8, Status = true });
        mapper.Setup(x => x.Map<GetOrderDetailDto>(It.IsAny<OrderDetail>())).Returns(new GetOrderDetailDto { OrderDetailId = 8 });
        var controller = Prepare(new OrderDetailController(service.Object, mapper.Object));
        Status(await controller.GetById(0)).Should().Be(400);
        Status(await controller.GetById(7)).Should().Be(404);
        Status(await controller.GetById(8)).Should().Be(200);
    }

    [Fact]
    public async Task StockMovement_GetById_CoversBadMissingAndSuccess()
    {
        var service = new Mock<IStockMovementService>();
        var mapper = new Mock<IMapper>();
        service.Setup(x => x.TGetByIdAsync(8)).ReturnsAsync(new StockMovement { StockMovementId = 8, Status = true });
        mapper.Setup(x => x.Map<GetStockMovementDto>(It.IsAny<StockMovement>())).Returns(new GetStockMovementDto { StockMovementId = 8 });
        var controller = Prepare(new StockMovementController(service.Object, mapper.Object));
        Status(await controller.GetById(0)).Should().Be(400);
        Status(await controller.GetById(7)).Should().Be(404);
        Status(await controller.GetById(8)).Should().Be(200);
    }

    private static T Prepare<T>(T controller, int? userId = null) where T : ControllerBase
    {
        var context = new DefaultHttpContext();
        if (userId.HasValue)
            context.User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, userId.Value.ToString()) }, "test"));
        controller.ControllerContext = new ControllerContext { HttpContext = context };
        return controller;
    }

    private static int Status(IActionResult result) => result switch
    {
        ObjectResult value => value.StatusCode ?? 200,
        StatusCodeResult value => value.StatusCode,
        _ => throw new InvalidOperationException(result.GetType().Name)
    };
}
