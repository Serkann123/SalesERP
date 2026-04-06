using SalesERP.UI.Dtos.RoleDto;

namespace SalesERP.UI.Services.Interfaces
{
    public interface IRoleService
    {
        Task<List<ResultRoleDto>> GetAllAsync();
        Task<UpdateRoleDto?> GetByIdAsync(int id);
        Task<bool> CreateAsync(CreateRoleDto createRoleDto);
        Task<bool> UpdateAsync(UpdateRoleDto updateRoleDto);
        Task<bool> DeleteAsync(int id);
    }
}
