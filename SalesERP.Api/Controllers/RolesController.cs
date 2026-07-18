using AutoMapper;
using Gridify;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Api.Extensions;
using SalesERP.Business.Abstract;
using SalesERP.DTO.RolesDto;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;

namespace SalesERP.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class RolesController : ControllerBase
{
    private readonly IRoleManagementService _roleService;
    private readonly IMapper _mapper;

    public RolesController(IRoleManagementService roleService, IMapper mapper)
    {
        _roleService = roleService;
        _mapper = mapper;
    }

    [HttpGet]
    [Authorize(Policy = AppPermissions.Role.Read)]
    public async Task<IActionResult> GetAll(
        [FromQuery] GridifyQuery query,
        CancellationToken cancellationToken)
    {
        var result = await _roleService.GetQuery()
            .GridifyToPagedResultAsync<AppRole, ResultRoleDto>(
                query,
                _mapper,
                cancellationToken);

        return Ok(result);
    }

    [HttpGet("options")]
    [Authorize(Policy = AppPermissions.Role.Read)]
    public async Task<IActionResult> GetOptions(CancellationToken cancellationToken)
    {
        var roles = await _roleService.GetAllAsync(cancellationToken);
        var result = _mapper.Map<List<ResultRoleDto>>(roles);

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [Authorize(Policy = AppPermissions.Role.Read)]
    public async Task<IActionResult> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
            return BadRequest("Geçersiz rol ID bilgisi.");

        var role = await _roleService.GetByIdAsync(
            id,
            cancellationToken);

        if (role is null)
            return NotFound("Rol bulunamadı.");

        return Ok(_mapper.Map<GetRoleDto>(role));
    }

    [HttpPost]
    [Authorize(Policy = AppPermissions.Role.Create)]
    public async Task<IActionResult> Create(CreateRoleDto dto)
    {
        var result = await _roleService.CreateAsync(dto);

        if (!result.Succeeded)
            return IdentityValidationProblem(result);

        return StatusCode(StatusCodes.Status201Created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = AppPermissions.Role.Update)]
    public async Task<IActionResult> Update(
        int id,
        UpdateRoleDto dto,
        CancellationToken cancellationToken)
    {
        if (id <= 0 || id != dto.Id)
            return BadRequest("Rol ID bilgileri uyuşmuyor.");

        var result = await _roleService.UpdateAsync(
            dto,
            cancellationToken);

        if (!result.Succeeded)
            return IdentityValidationProblem(result);

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = AppPermissions.Role.Delete)]
    public async Task<IActionResult> Delete(
        int id,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
            return BadRequest("Geçersiz rol ID bilgisi.");

        var result = await _roleService.DeleteAsync(
            id,
            cancellationToken);

        if (!result.Succeeded)
            return IdentityValidationProblem(result);

        return NoContent();
    }

    private IActionResult IdentityValidationProblem(IdentityResult result)
    {
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(
                error.Code,
                error.Description);
        }

        return ValidationProblem(ModelState);
    }
}