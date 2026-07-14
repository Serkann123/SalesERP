using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Api.Extensions;
using SalesERP.DTO.FilterDto;
using SalesERP.DTO.UserDto;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Authorization;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;

        public UsersController(IMapper mapper, UserManager<AppUser> userManager)
        {
            _userManager = userManager;
            _mapper = mapper;
        }

        private IQueryable<AppUser> GetQuery()
        {
            return _userManager.Users
                .OrderBy(x => x.UserName);
        }

        [HttpGet("Filter")]
        [Authorize(Policy = AppPermissions.User.Read)]
        public async Task<IActionResult> GetFiltered([FromQuery] BaseFilterRequestDto filterDto)
        {
            var query = GetQuery();

            var pagedResult = await FilterHelper.GetFilteredPagedAsync<AppUser, ResultUserDto>(query, filterDto, _mapper);

            if (pagedResult.Data == null || !pagedResult.Data.Any())
                return NotFound(new { Message = "Kayıt bulunamadı" });

            foreach (var userDto in pagedResult.Data)
            {
                var appUser = await _userManager.FindByIdAsync(userDto.Id.ToString());
                if (appUser != null)
                {
                    var roles = await _userManager.GetRolesAsync(appUser);
                    userDto.Roles = roles.ToList();
                }
            }

            return Ok(pagedResult);
        }
    }
}
