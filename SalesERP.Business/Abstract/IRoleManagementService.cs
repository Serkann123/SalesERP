using Microsoft.AspNetCore.Identity;
using SalesERP.DTO.RolesDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Abstract;

public interface IRoleManagementService
{
    IQueryable<AppRole> GetQuery();
    Task<List<AppRole>> GetAllAsync(CancellationToken cancellationToken);
    Task<AppRole?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<IdentityResult> CreateAsync(CreateRoleDto dto);
    Task<IdentityResult> UpdateAsync(UpdateRoleDto dto, CancellationToken cancellationToken);
    Task<IdentityResult> DeleteAsync(int id, CancellationToken cancellationToken);
}