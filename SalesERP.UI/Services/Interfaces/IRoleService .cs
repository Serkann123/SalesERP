using Microsoft.AspNetCore.Identity;
using SalesERP.UI.Dtos.RoleDto;
using SalesERP.UI.ViewModel;
using X.PagedList;

namespace SalesERP.UI.Services.Interfaces
{
    public interface IRoleService
    {
        Task<List<ResultRoleDto>> GetAllAsync();
        Task<UpdateRoleDto?> GetByIdAsync(int id);
        Task<IdentityResult> CreateAsync(CreateRoleDto createRoleDto);
        Task<IdentityResult> UpdateAsync(UpdateRoleDto updateRoleDto);
        Task<IdentityResult> DeleteAsync(int id);
        Task<IPagedList<ResultRoleDto>> GetFilteredAsync(BaseFilterRequest req);
    }
}
