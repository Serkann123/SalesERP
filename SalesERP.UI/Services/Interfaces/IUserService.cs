using Microsoft.AspNetCore.Identity;
using SalesERP.UI.Dtos.UserDto;
using SalesERP.UI.ViewModel;
using X.PagedList;

namespace SalesERP.UI.Services.Interfaces
{
    public interface IUserService
    {
        Task<List<ResultUserDto>> GetAllAsync();
        Task<UpdateUserDto?> GetByIdAsync(int id);
        Task<IdentityResult> CreateAsync(CreateUserDto createUserDto);
        Task<IdentityResult> UpdateAsync(UpdateUserDto updateUserDto);
        Task<IdentityResult> DeleteAsync(int id);
        Task<IPagedList<ResultUserDto>> GetFilteredAsync(BaseFilterRequest req);
    }
}
