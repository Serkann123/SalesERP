using Microsoft.AspNetCore.Identity;
using SalesERP.UI.Dtos.RoleDto;
using SalesERP.UI.ViewModel.Comon;
using X.PagedList;

namespace SalesERP.UI.Services.Interfaces.Business
{
    public interface IRoleService
    {
        Task<IPagedList<ResultRoleDto>> GetAllAsync(GridifyRequest request);
        Task<List<ResultRoleDto>> GetAllAsync();
        Task<UpdateRoleDto?> GetByIdAsync(int id);
        Task<IdentityResult> CreateAsync(CreateRoleDto createRoleDto);
        Task<IdentityResult> UpdateAsync(UpdateRoleDto updateRoleDto);
        Task<IdentityResult> DeleteAsync(int id);
    }
}
