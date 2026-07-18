using AutoMapper;
using Gridify;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Api.Extensions;
using SalesERP.Business.Abstract;
using SalesERP.DTO.UserDto;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;
using System.Security.Claims;

namespace SalesERP.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class UsersController : ControllerBase
{
    private static readonly HashSet<string>
        ConflictErrorCodes = new(
            StringComparer.OrdinalIgnoreCase)
        {
            "CurrentUserCannotBeDeactivated",
            "LastAdminCannotBeDeactivated",
            "LastAdminRoleCannotBeChanged"
        };

    private readonly IUserManagementService _userService;
    private readonly IMapper _mapper;

    public UsersController(
        IUserManagementService userService,
        IMapper mapper)
    {
        _userService = userService;
        _mapper = mapper;
    }

    [HttpGet]
    [Authorize(Policy = AppPermissions.User.Read)]
    public async Task<IActionResult> GetAll(
        [FromQuery] GridifyQuery query,
        CancellationToken cancellationToken)
    {
        var result = await _userService
            .GetQuery()
            .GridifyToPagedResultAsync<
                AppUser,
                ResultUserDto>(
                    query,
                    _mapper,
                    cancellationToken);

        var roleNames = await _userService.GetRoleNamesAsync(
                result.Data.Select(x => x.Id),
                cancellationToken);

        foreach (var user in result.Data)
        {
            user.RoleName = roleNames.GetValueOrDefault(user.Id);
        }
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [Authorize(Policy = AppPermissions.User.Read)]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return BadRequest("Geçersiz kullanıcı ID bilgisi.");
        }

        var user =
            await _userService.GetByIdAsync(
                id,
                cancellationToken);

        if (user is null)
        {
            return NotFound("Kullanıcı bulunamadı.");
        }

        var dto = _mapper.Map<GetUserDto>(user);

        dto.RoleName =
            await _userService.GetRoleNameAsync(
                user.Id,
                cancellationToken);
        return Ok(dto);
    }

    [HttpPost]
    [Authorize(Policy = AppPermissions.User.Create)]
    public async Task<IActionResult> Create(
        CreateUserDto dto,
        CancellationToken cancellationToken)
    {
        var (result, userId) =
            await _userService.CreateAsync(
                dto,
                cancellationToken);

        if (!result.Succeeded)
            return IdentityErrorResult(result);

        return CreatedAtAction(
            nameof(GetById),
            new { id = userId },
            new { Id = userId });
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = AppPermissions.User.Update)]
    public async Task<IActionResult> Update(
        int id,
        UpdateUserDto dto,
        CancellationToken cancellationToken)
    {
        if (id <= 0 || id != dto.Id)
        {
            return BadRequest("Kullanıcı ID bilgileri uyuşmuyor.");
        }

        var currentUserId =
            GetCurrentUserId();

        if (!currentUserId.HasValue)
            return Unauthorized();

        var result =
            await _userService.UpdateAsync(
                dto,
                currentUserId.Value,
                cancellationToken);

        if (!result.Succeeded)
            return IdentityErrorResult(result);

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = AppPermissions.User.Delete)]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
        {
            return BadRequest("Geçersiz kullanıcı ID bilgisi.");
        }

        var currentUserId =
            GetCurrentUserId();

        if (!currentUserId.HasValue)
            return Unauthorized();

        var result =
            await _userService.DeleteAsync(
                id,
                currentUserId.Value,
                cancellationToken);

        if (!result.Succeeded)
            return IdentityErrorResult(result);

        return NoContent();
    }

    private int? GetCurrentUserId()
    {
        var claimValue =
            User.FindFirstValue(
                ClaimTypes.NameIdentifier) ??
            User.FindFirstValue("sub");

        return int.TryParse(
            claimValue,
            out var userId)
                ? userId
                : null;
    }

    private IActionResult IdentityErrorResult(
        IdentityResult result)
    {
        var conflictError =
            result.Errors.FirstOrDefault(
                x => ConflictErrorCodes.Contains(
                    x.Code));

        if (conflictError is not null)
            return Conflict(
                conflictError.Description);

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(
                error.Code,
                error.Description);
        }

        return ValidationProblem(ModelState);
    }
}