using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Api.Extensions;
using SalesERP.DataAccess.Concrete;
using SalesERP.DTO.FilterDto;
using SalesERP.DTO.UserDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : BaseFilterController<AppUser, ResultUserDto>
    {
        private readonly UserManager<AppUser> _userManager;

        public UsersController(IMapper mapper, SalesERPContext context, UserManager<AppUser> userManager)
            : base(context, mapper)
        {
            _userManager = userManager;
        }

        public override async Task<IActionResult> GetFiltered([FromQuery] BaseFilterRequestDto filterDto)
        {
            var query = GetQuery();

            var pagedResult = await FilterHelper.GetFilteredPagedAsync<AppUser, ResultUserDto>(query, filterDto, _mapper);

            foreach (var userDto in pagedResult.Data)
            {
                var appUser = await _userManager.FindByIdAsync(userDto.Id.ToString());
                if (appUser != null)
                {
                    var roles = await _userManager.GetRolesAsync(appUser);
                    userDto.Roles = roles.ToList();
                }
            }

            if (pagedResult.Data == null || !pagedResult.Data.Any())
                return NotFound(new { Message = "Kayıt bulunamadı" });

            return Ok(pagedResult);
        }
    }
}
