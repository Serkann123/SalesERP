using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Api.Extensions;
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

        public UsersController(IMapper mapper, UserManager<AppUser> userManager)
            : base(mapper)
        {
            _userManager = userManager;
        }

        protected override IQueryable<AppUser> GetQuery()
        {
            return _userManager.Users.AsQueryable();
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
