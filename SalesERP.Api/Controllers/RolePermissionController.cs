using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
using SalesERP.DTO.PermissionDto;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolePermissionController : ControllerBase
    {
        private readonly IRolePermissionService _rolePermissionService;
        private readonly RoleManager<AppRole> _roleManager;
        private readonly IMapper _mapper;

        public RolePermissionController(
            IRolePermissionService rolePermissionService,
            RoleManager<AppRole> roleManager,
            IMapper mapper)
        {
            _rolePermissionService = rolePermissionService;
            _roleManager = roleManager;
            _mapper = mapper;
        }

        [HttpGet]
        [Authorize(Policy = AppPermissions.Role.Read)]
        public async Task<IActionResult> GetAllPermissions()
        {
            var permissions =
                await _rolePermissionService.TGetAllPermissionsAsync();

            return Ok(
                _mapper.Map<List<ResultPermissionDto>>(permissions));
        }

        [HttpGet("{roleId:int}")]
        [Authorize(Policy = AppPermissions.Role.Read)]
        public async Task<IActionResult> GetRolePermissions(int roleId)
        {
            var role = await _roleManager.FindByIdAsync(
                roleId.ToString());

            if (role == null)
                return NotFound("Rol bulunamadı.");

            var permissions =
                await _rolePermissionService.TGetAllPermissionsAsync();

            var selectedPermissionIds =
                await _rolePermissionService
                    .TGetPermissionIdsByRoleIdAsync(roleId);

            var selectedIds = selectedPermissionIds.ToHashSet();

            var permissionDtos =
                _mapper.Map<List<ResultPermissionDto>>(permissions);

            foreach (var permission in permissionDtos)
            {
                permission.IsSelected = selectedIds.Contains(
                    permission.PermissionId);
            }

            var result =
                _mapper.Map<ResultRolePermissionDto>(role);

            result.Permissions = permissionDtos;

            return Ok(result);
        }

        [HttpPut("{roleId:int}")]
        [Authorize(Policy = AppPermissions.Role.ManagePermissions)]
        public async Task<IActionResult> UpdateRolePermissions(
            int roleId,
            UpdateRolePermissionDto dto)
        {
            var role = await _roleManager.FindByIdAsync(
                roleId.ToString());

            if (role == null)
                return NotFound("Rol bulunamadı.");

            var updated = await _rolePermissionService
                .TUpdateRolePermissionsAsync(
                    roleId,
                    dto.PermissionIds);

            if (!updated)
            {
                return BadRequest(
                    "Geçersiz permission bilgisi gönderildi.");
            }

            return Ok(
                "Rol yetkileri başarıyla güncellendi.");
        }
    }
}