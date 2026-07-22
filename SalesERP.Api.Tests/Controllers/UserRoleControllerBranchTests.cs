using System.Security.Claims;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SalesERP.Api.Controllers;
using SalesERP.Business.Abstract;
using SalesERP.DTO.RolesDto;
using SalesERP.DTO.UserDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Tests.Controllers;

public sealed class UserRoleControllerBranchTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task UserGetById_InvalidId_Returns400(int id) =>
        Status(await UserController().GetById(id, default)).Should().Be(400);

    [Fact]
    public async Task UserGetById_Missing_Returns404()
    {
        var service = new Mock<IUserManagementService>();
        service.Setup(x => x.GetByIdAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync((AppUser?)null);
        Status(await UserController(service).GetById(99, default)).Should().Be(404);
    }

    [Fact]
    public async Task UserCreate_SuccessReturns201_AndFailureReturns400()
    {
        var service = new Mock<IUserManagementService>();
        service.Setup(x => x.CreateAsync(It.IsAny<CreateUserDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((IdentityResult.Success, 12));
        Status(await UserController(service).Create(new CreateUserDto(), default)).Should().Be(201);

        service.Setup(x => x.CreateAsync(It.IsAny<CreateUserDto>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((IdentityResult.Failed(new IdentityError { Code = "DuplicateUserName", Description = "duplicate" }), (int?)null));
        Status(await UserController(service).Create(new CreateUserDto(), default)).Should().Be(400);
    }

    [Fact]
    public async Task UserUpdate_RouteBodyMismatch_Returns400WithoutServiceCall()
    {
        var service = new Mock<IUserManagementService>();
        Status(await UserController(service, 1).Update(2, new UpdateUserDto { Id = 3 }, default)).Should().Be(400);
        service.Verify(x => x.UpdateAsync(It.IsAny<UpdateUserDto>(), It.IsAny<int>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UserUpdate_WithoutUserClaim_Returns401()
    {
        Status(await UserController().Update(2, new UpdateUserDto { Id = 2 }, default)).Should().Be(401);
    }

    [Theory]
    [InlineData(true, 204)]
    [InlineData(false, 400)]
    public async Task UserUpdate_MapsIdentityResult(bool success, int expected)
    {
        var service = new Mock<IUserManagementService>();
        service.Setup(x => x.UpdateAsync(It.IsAny<UpdateUserDto>(), 1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(success ? IdentityResult.Success : IdentityResult.Failed(new IdentityError { Code = "DuplicateEmail", Description = "duplicate" }));
        Status(await UserController(service, 1).Update(2, new UpdateUserDto { Id = 2 }, default)).Should().Be(expected);
    }

    [Fact]
    public async Task UserDelete_ProtectedBusinessFailuresReturn409()
    {
        foreach (var code in new[] { "CurrentUserCannotBeDeactivated", "LastAdminCannotBeDeactivated", "LastAdminRoleCannotBeChanged" })
        {
            var service = new Mock<IUserManagementService>();
            service.Setup(x => x.DeleteAsync(2, 1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(IdentityResult.Failed(new IdentityError { Code = code, Description = code }));
            Status(await UserController(service, 1).Delete(2, default)).Should().Be(409);
        }
    }

    [Fact]
    public async Task UserDelete_SuccessReturns204()
    {
        var service = new Mock<IUserManagementService>();
        service.Setup(x => x.DeleteAsync(2, 1, It.IsAny<CancellationToken>())).ReturnsAsync(IdentityResult.Success);
        Status(await UserController(service, 1).Delete(2, default)).Should().Be(204);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task RoleGetById_InvalidId_Returns400(int id) =>
        Status(await RoleController().GetById(id, default)).Should().Be(400);

    [Fact]
    public async Task RoleCreate_MapsSuccessAndDuplicateFailure()
    {
        var service = new Mock<IRoleManagementService>();
        service.Setup(x => x.CreateAsync(It.IsAny<CreateRoleDto>())).ReturnsAsync(IdentityResult.Success);
        Status(await RoleController(service).Create(new CreateRoleDto { Name = "Test" })).Should().Be(201);
        service.Setup(x => x.CreateAsync(It.IsAny<CreateRoleDto>())).ReturnsAsync(
            IdentityResult.Failed(new IdentityError { Code = "DuplicateRoleName", Description = "duplicate" }));
        Status(await RoleController(service).Create(new CreateRoleDto { Name = "Test" })).Should().Be(400);
    }

    [Fact]
    public async Task RoleUpdate_MismatchedIdReturns400()
    {
        var service = new Mock<IRoleManagementService>();
        Status(await RoleController(service).Update(1, new UpdateRoleDto { Id = 2 }, default)).Should().Be(400);
        service.Verify(x => x.UpdateAsync(It.IsAny<UpdateRoleDto>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Theory]
    [InlineData(true, 204)]
    [InlineData(false, 400)]
    public async Task RoleDelete_MapsIdentityResult(bool success, int expected)
    {
        var service = new Mock<IRoleManagementService>();
        service.Setup(x => x.DeleteAsync(2, It.IsAny<CancellationToken>())).ReturnsAsync(
            success ? IdentityResult.Success : IdentityResult.Failed(new IdentityError { Code = "RoleInUse", Description = "in use" }));
        Status(await RoleController(service).Delete(2, default)).Should().Be(expected);
    }

    private static UsersController UserController(Mock<IUserManagementService>? service = null, int? currentUser = null)
    {
        var context = new DefaultHttpContext();
        if (currentUser.HasValue)
            context.User = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, currentUser.Value.ToString()) }, "test"));
        return new UsersController((service ?? new Mock<IUserManagementService>()).Object, Mock.Of<IMapper>())
            { ControllerContext = new ControllerContext { HttpContext = context } };
    }

    private static RolesController RoleController(Mock<IRoleManagementService>? service = null) =>
        new((service ?? new Mock<IRoleManagementService>()).Object, Mock.Of<IMapper>())
        { ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() } };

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
}
