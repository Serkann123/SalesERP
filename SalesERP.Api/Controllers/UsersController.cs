using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Api.Extensions;
using SalesERP.DataAccess.Concrete;
using SalesERP.DTO.CategoryDto;
using SalesERP.DTO.FilterDto;
using SalesERP.DTO.UserDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly SalesERPContext _context;

        public UsersController(IMapper mapper, SalesERPContext context)
        {
            _mapper = mapper;
            _context = context;
        }


        [HttpGet("GetUsersFilter")]
        public async Task<IActionResult> GetUsersFilter([FromQuery] BaseFilterRequestDto filterDto)
        {
            var result = await FilterHelper.GetFilteredPagedAsync<AppUser, ResultUserDto>
                (_context.AppUsers.AsQueryable(), filterDto, _mapper);

            return Ok(result);
        }
    }
}
