using AutoMapper;
using Gridify;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Api.Extensions;
using SalesERP.DTO.RolesDto;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;

namespace SalesERP.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RolesController : ControllerBase
{
    private readonly RoleManager<AppRole> _roleManager;
    private readonly IMapper _mapper;

    public RolesController(IMapper mapper, RoleManager<AppRole> roleManager)
    {
        _mapper = mapper;
        _roleManager = roleManager;
    }

    private IQueryable<AppRole> GetQuery() => _roleManager.Roles.OrderBy(x => x.Name);

    [HttpGet]
    [Authorize(Policy = AppPermissions.Role.Read)]
    public async Task<IActionResult> GetAll([FromQuery] GridifyQuery query,
        CancellationToken cancellationToken)
    {
        var result = await GetQuery().GridifyToPagedResultAsync
            <AppRole, ResultRoleDto>(query, _mapper, cancellationToken);
        return Ok(result);
    }
}