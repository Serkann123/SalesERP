using Microsoft.AspNetCore.Identity;
using SalesERP.UI.Dtos.RoleDto;
using SalesERP.UI.Services.Interfaces.Infrastructure;

namespace SalesERP.UI.Services.Interfaces.Business
{
    public interface IRoleService : IFilteredService<ResultRoleDto>
    {
        Task<List<ResultRoleDto>> GetAllAsync();
        Task<UpdateRoleDto?> GetByIdAsync(int id);
        Task<IdentityResult> CreateAsync(CreateRoleDto createRoleDto);
        Task<IdentityResult> UpdateAsync(UpdateRoleDto updateRoleDto);
        Task<IdentityResult> DeleteAsync(int id);
    }
}
