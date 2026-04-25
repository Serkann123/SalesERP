using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Api.Extensions;
using SalesERP.DataAccess.Concrete;
using SalesERP.DTO.FilterDto;
using SalesERP.DTO.RolesDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly SalesERPContext _context;

        public RolesController(IMapper mapper, SalesERPContext context)
        {
            _mapper = mapper;
            _context = context;
        }


        [HttpGet("GetRolesFilter")]
        public async Task<IActionResult> GetRolesFilter([FromQuery] BaseFilterRequestDto filterDto)
        {
            var result = await FilterHelper.GetFilteredPagedAsync<AppRole, ResultRoleDto>
                (_context.AppRoles.AsQueryable(), filterDto, _mapper);

            return Ok(result);
        }
    }
}
