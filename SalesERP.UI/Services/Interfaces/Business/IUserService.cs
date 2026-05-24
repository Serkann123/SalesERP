using Microsoft.AspNetCore.Identity;
using SalesERP.UI.Dtos.UserDto;
using SalesERP.UI.Services.Interfaces.Infrastructure;

namespace SalesERP.UI.Services.Interfaces.Business
{
    public interface IUserService: IFilteredService<ResultUserDto>
    {
        Task<List<ResultUserDto>> GetAllAsync();
        Task<UpdateUserDto?> GetByIdAsync(int id);
        Task<IdentityResult> CreateAsync(CreateUserDto createUserDto);
        Task<IdentityResult> UpdateAsync(UpdateUserDto updateUserDto);
        Task<IdentityResult> DeleteAsync(int id);
    }
}
