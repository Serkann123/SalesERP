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

        public UserService(UserManager<AppUser> userManager, IHttpClientFactory httpClientFactory)
         : base(httpClientFactory)
        {
            _userManager = userManager;
        }

        public async Task<IdentityResult> CreateAsync(CreateUserDto createUserDto)
        {
            // Implicit operatörü kullanarak CreateUserDto'yu AppUser'a otomatik çeviriyoruz.
            AppUser appUser = createUserDto;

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
            var resultUserDtos = new List<ResultUserDto>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);

                resultUserDtos.Add(new ResultUserDto
                {
                    Id = user.Id,
                    Name = user.Name,
                    Surname = user.Surname,
                    UserName = user.UserName,
                    PhoneNumber = user.PhoneNumber,
                    ImageUrl = user.ImageUrl,
                    Email = user.Email,
                    Roles = roles.ToList()
                });
            }

            return resultUserDtos;
        }

        public Task<IPagedList<ResultUserDto>> GetAllAsync(GridifyRequest request)
        {
            return GetPagedListAsync<ResultUserDto>("Users", request);
        }

        public async Task<UpdateUserDto?> GetByIdAsync(int id)
        {
            var user = await _userManager.FindByIdAsync(id.ToString());

            if (user == null) return null;

            // AppUser nesnesi doðrudan UpdateUserDto türüne atanabilir hale geldi.
            UpdateUserDto dto = user;

            var roles = await _userManager.GetRolesAsync(user);
            dto.RoleName = roles.FirstOrDefault();

            return dto;
        }

        public async Task<IdentityResult> UpdateAsync(UpdateUserDto updateUserDto)
        {
            var user = await _userManager.FindByIdAsync(updateUserDto.Id.ToString());

            if (user == null)
                return IdentityResult.Failed(new IdentityError { Description = "Kullanýcý bulunamadý." });

            user.Name = updateUserDto.Name;
            user.Surname = updateUserDto.Surname;
            user.UserName = updateUserDto.UserName;
            user.PhoneNumber = updateUserDto.PhoneNumber;
            user.ImageUrl = updateUserDto.ImageUrl;
            user.Email = updateUserDto.Email;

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
