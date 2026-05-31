using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SalesERP.Entity.Concrete;
using SalesERP.UI.Dtos.UserDto;
using SalesERP.UI.Services.Implementations.Infrastructure;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.ViewModel.Comon;
using X.PagedList;

namespace SalesERP.UI.Services.Implementations.Business
{
    public class UserService : BaseService, IUserService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IMapper _mapper;

        public UserService(UserManager<AppUser> userManager, IMapper mapper, IHttpClientFactory httpClientFactory) : base(httpClientFactory)
        {
            _userManager = userManager;
            _mapper = mapper;
        }

        public async Task<IdentityResult> CreateAsync(CreateUserDto createUserDto)
        {
            var appUser = _mapper.Map<AppUser>(createUserDto);
            var result = await _userManager.CreateAsync(appUser, createUserDto.Password);

            if (result.Succeeded && !string.IsNullOrEmpty(createUserDto.RoleName))
            {
                await _userManager.AddToRoleAsync(appUser, createUserDto.RoleName);
            }

            return result;
        }

        public async Task<IdentityResult> DeleteAsync(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());

            if (user == null)
                return IdentityResult.Failed(new IdentityError { Description = "Kullanýcý Bulunamadý" });

            return await _userManager.DeleteAsync(user);
        }

        public async Task<List<ResultUserDto>> GetAllAsync()
        {
            var users = await _userManager.Users.OrderBy(x => x.Id).ToListAsync();
            return _mapper.Map<List<ResultUserDto>>(users);
        }

        public async Task<UpdateUserDto?> GetByIdAsync(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());

            if (user == null) return null;

            var dto = _mapper.Map<UpdateUserDto>(user);

            var roles = await _userManager.GetRolesAsync(user);
            dto.RoleName = roles.FirstOrDefault();

            return dto;
        }

        public async Task<IPagedList<ResultUserDto>> GetFilteredAsync(BaseFilterRequest req)
        {
            return await GetPagedListAsync<ResultUserDto>("Users/Filter", req);
        }

        public async Task<IdentityResult> UpdateAsync(UpdateUserDto updateUserDto)
        {
            var user = await _userManager.FindByIdAsync(updateUserDto.Id.ToString());

            if (user == null)
                return IdentityResult.Failed(new IdentityError { Description = "Kullanýcý bulunamadý." });

            _mapper.Map(updateUserDto, user);

            var result = await _userManager.UpdateAsync(user);

            // Password
            if (result.Succeeded && !string.IsNullOrEmpty(updateUserDto.Password))
            {
                // Eski þifreyi sil
                await _userManager.RemovePasswordAsync(user);

                var passwordResult = await _userManager.AddPasswordAsync(user, updateUserDto.Password);
                return passwordResult;
            }

            // Role
            if (result.Succeeded && !string.IsNullOrEmpty(updateUserDto.RoleName))
            {
                var currentRoles = await _userManager.GetRolesAsync(user);

                // Eski rolü sil
                await _userManager.RemoveFromRolesAsync(user, currentRoles);

                // Yeni rolü ekle
                await _userManager.AddToRoleAsync(user, updateUserDto.RoleName);
            }

            return result;
        }
    }
}
