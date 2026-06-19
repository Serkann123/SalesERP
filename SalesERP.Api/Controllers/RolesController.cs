using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Api.Extensions;
using SalesERP.DTO.FilterDto;
using SalesERP.DTO.RolesDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly RoleManager<AppRole> _roleManager;
        private readonly IMapper _mapper;

        public RolesController(IMapper mapper, RoleManager<AppRole> roleManager)
        {
            _roleManager = roleManager;
            _mapper = mapper;
        }

        private IQueryable<AppRole> GetQuery()
        {
            return _roleManager.Roles.AsQueryable();
        }

        [HttpGet("Filter")]
        public async Task<IActionResult> GetFiltered([FromQuery] BaseFilterRequestDto filterDto)
        {
            var query = GetQuery();

            var pagedResult = await FilterHelper.GetFilteredPagedAsync<AppRole, ResultRoleDto>
                (query, filterDto, _mapper);

            if (pagedResult.Data == null || !pagedResult.Data.Any())
                return NotFound(new { Message = "Kayıt bulunamadı" });

            return Ok(pagedResult);
        }
    }
}
