using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SalesERP.Entity.Concrete;
using SalesERP.UI.Dtos.RoleDto;
using SalesERP.UI.Services.Implementations.Infrastructure;
using SalesERP.UI.Services.Interfaces.Business;

namespace SalesERP.UI.Services.Implementations.Business
{
    public class RolesService : BaseFilterService<ResultRoleDto>, IRoleService
    {
        private readonly RoleManager<AppRole> _roleManager;
        public RolesService(IHttpClientFactory httpClientFactory, RoleManager<AppRole> roleManager) 
            : base(httpClientFactory, "Roles")
        {
            _roleManager = roleManager;
        }

        public async Task<IdentityResult> CreateAsync(CreateRoleDto createRoleDto)
        {
            // CreateRoleDto otomatik olarak AppRole nesnesine dönüþüyor.
            AppRole role = createRoleDto;
            return await _roleManager.CreateAsync(role);
        }

        public async Task<IdentityResult> DeleteAsync(int id)
        {
            var role = await _roleManager.FindByIdAsync(id.ToString());
            if (role == null)
                return IdentityResult.Failed(new IdentityError { Description = "Rol bulunamadý." });

            return await _roleManager.DeleteAsync(role);
        }

        public async Task<List<ResultRoleDto>> GetAllAsync()
        {
            var roles = await _roleManager.Roles.OrderBy(x => x.Id).ToListAsync();
            // Select içindeki (ResultRoleDto) conversion ifadesi implicit operatörü tetikler.
            return roles.Select(role => (ResultRoleDto)role).ToList();
        }

        public async Task<UpdateRoleDto?> GetByIdAsync(int id)
        {
            var role = await _roleManager.FindByIdAsync(id.ToString());

            if (role == null)
                return null;

            // Veritabanýndan gelen AppRole, UpdateRoleDto'ya doðrudan atanabiliyor.
            UpdateRoleDto dto = role;
            return dto;
        }

        public async Task<IdentityResult> UpdateAsync(UpdateRoleDto updateRoleDto)
        {
            var role = await _roleManager.FindByIdAsync(updateRoleDto.Id.ToString());

            if (role == null)
                return IdentityResult.Failed(new IdentityError { Description = "Rol bulunamadý." });

            role.Name = updateRoleDto.Name;
            role.Description = updateRoleDto.Description;

            return await _roleManager.UpdateAsync(role);
        }
    }
}
