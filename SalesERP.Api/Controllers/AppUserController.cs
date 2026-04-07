using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SalesERP.Business.Abstract;
using SalesERP.DTO.UserDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppUserController : ControllerBase
    {
        private readonly IAppUserService _userService;
        private readonly IMapper _mapper;

        public AppUserController(IAppUserService userService, IMapper mapper)
        {
            _userService = userService;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> UserGet()
        {
            var values = await _userService.TGetAllAsync();
            return Ok(_mapper.Map<List<ResultUserDto>>(values));
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser(CreateUserDto createUserDto)
        {
            await _userService.TCreateAsync(_mapper.Map<AppUser>(createUserDto));
            return Ok("Kullanýcý baþarýyla eklendi");
        }

        [HttpPut]
        public async Task<IActionResult> UpdateUser(UpdateUserDto updateUserDto)
        {
            await _userService.TUpdateAsync(_mapper.Map<AppUser>(updateUserDto));
            return Ok("Kullanýcý baþarýyla güncellendi");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var entity = await _userService.TGetByIdAsync(id);
            await _userService.TDeleteAsync(entity);
            return Ok("Kullanýcý baþarýyla silindi");
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            var value = await _userService.TGetByIdAsync(id);
            return Ok(_mapper.Map<GetUserDto>(value));
        }
    }
}
