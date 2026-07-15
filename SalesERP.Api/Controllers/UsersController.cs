using AutoMapper;
using Gridify;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Api.Extensions;
using SalesERP.DTO.UserDto;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;

namespace SalesERP.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsersController : ControllerBase
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IMapper _mapper;

    public UsersController(IMapper mapper, UserManager<AppUser> userManager)
    {
        _mapper = mapper;
        _userManager = userManager;
    }

    private IQueryable<AppUser> GetQuery()
    {
        return _userManager.Users.OrderBy(x => x.UserName);
    }

    [HttpGet]
    [Authorize(Policy = AppPermissions.User.Read)]
    public async Task<IActionResult> GetAll([FromQuery] GridifyQuery query,
        CancellationToken cancellationToken)
    {
        var result = await GetQuery().GridifyToPagedResultAsync
            <AppUser, ResultUserDto>(query, _mapper, cancellationToken);

        foreach (var userDto in result.Data)
        {
            var appUser = await _userManager.FindByIdAsync(userDto.Id.ToString());
            if (appUser is null) continue;

            var roles = await _userManager.GetRolesAsync(appUser);
            userDto.Roles = roles.ToList();
        }

        return Ok(result);
    }
}