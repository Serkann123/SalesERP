using Microsoft.AspNetCore.Identity;
using SalesERP.UI.Dtos.UserDto;
using SalesERP.UI.ViewModels.Common;
using X.PagedList;

namespace SalesERP.UI.Services.Interfaces.Business;

public interface IUserService
{
    Task<IPagedList<ResultUserDto>> GetAllAsync(GridifyRequest request);

    Task<List<ResultUserDto>> GetAllAsync();

    Task<UpdateUserDto?> GetByIdAsync(int id);

    Task<IdentityResult> CreateAsync(
        CreateUserDto dto);

    Task<IdentityResult> UpdateAsync(
        UpdateUserDto dto);

    Task<IdentityResult> DeleteAsync(int id);
}