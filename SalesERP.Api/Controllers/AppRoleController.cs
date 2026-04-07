using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
using SalesERP.DTO.RoleDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppRoleController : ControllerBase
    {
        private readonly IAppRoleService _roleService;
        private readonly IMapper _mapper;

        public AppRoleController(IAppRoleService roleService, IMapper mapper)
        {
            _roleService = roleService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> RoleGet()
        {
            var values = await _roleService.TGetAllAsync();
            return Ok(_mapper.Map<List<ResultRoleDto>>(values));
        }

        [HttpPost]
        public async Task<IActionResult> CreateRole(CreateRoleDto createRoleDto)
        {
            await _roleService.TCreateAsync(_mapper.Map<AppRole>(createRoleDto));
            return Ok("Rol baþarýyla eklendi");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateRole(UpdateRoleDto updateRoleDto)
        {
            await _roleService.TUpdateAsync(_mapper.Map<AppRole>(updateRoleDto));
            return Ok("Rol baþarýyla güncellendi");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRole(int id)
        {
            var entity = await _roleService.TGetByIdAsync(id);
            await _roleService.TDeleteAsync(entity);
            return Ok("Rol baþarýyla silindi");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetRole(int id)
        {
            var value = await _roleService.TGetByIdAsync(id);
            return Ok(_mapper.Map<GetRoleDto>(value));
        }
    }
}
