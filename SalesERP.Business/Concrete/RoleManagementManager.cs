using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SalesERP.Business.Abstract;
using SalesERP.DataAccess.Concrete;
using SalesERP.DTO.RolesDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Concrete;

public class RoleManagementManager : IRoleManagementService
{
    private static readonly HashSet<string> ProtectedRoleNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "Admin",
        "SalesRepresentative"
    };

    private readonly RoleManager<AppRole> _roleManager;
    private readonly SalesERPContext _context;

    public RoleManagementManager(RoleManager<AppRole> roleManager, SalesERPContext context)
    {
        _roleManager = roleManager;
        _context = context;
    }

    public IQueryable<AppRole> GetQuery()
    {
        return _roleManager.Roles
            .AsNoTracking()
            .OrderBy(x => x.Name);
    }

    public Task<List<AppRole>> GetAllAsync(CancellationToken cancellationToken)
    {
        return _roleManager.Roles
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ToListAsync(cancellationToken);
    }

    public Task<AppRole?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        if (id <= 0)
            return Task.FromResult<AppRole?>(null);

        return _context.Roles
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);
    }

    public async Task<IdentityResult> CreateAsync(CreateRoleDto dto)
    {
        var role = new AppRole
        {
            Name = dto.Name,
            Description = dto.Description,
            Status = true
        };

        return await _roleManager.CreateAsync(role);
    }

    public async Task<IdentityResult> UpdateAsync(
      UpdateRoleDto dto,
      CancellationToken cancellationToken)
    {
        var role = await _context.Roles
            .FirstOrDefaultAsync(
                x => x.Id == dto.Id,
                cancellationToken);

        if (role is null)
        {
            return Failed(
                "RoleNotFound",
                "Rol bulunamadı.");
        }

        var protectedRole =
            IsProtectedRole(role.Name);

        if (protectedRole &&
            !string.Equals(
                role.Name,
                dto.Name,
                StringComparison.OrdinalIgnoreCase))
        {
            return Failed(
                "ProtectedRoleName",
                $"{role.Name} sistem rolünün adı değiştirilemez.");
        }

        if (protectedRole &&
            dto.Status == false)
        {
            return Failed(
                "ProtectedRoleStatus",
                $"{role.Name} sistem rolü pasif hâle getirilemez.");
        }

        if (dto.Status == false)
        {
            var assignedToUser =
                await _context.UserRoles.AnyAsync(
                    x => x.RoleId == role.Id,
                    cancellationToken);

            if (assignedToUser)
            {
                return Failed(
                    "RoleAssignedToUser",
                    "Kullanıcılara atanmış bir rol pasif hâle getirilemez.");
            }
        }

        role.Name = dto.Name;
        role.Description = dto.Description;

        if (dto.Status.HasValue)
            role.Status = dto.Status.Value;

        return await _roleManager.UpdateAsync(role);
    }

    public async Task<IdentityResult> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var role = await _context.Roles
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        if (role is null)
            return Failed("RoleNotFound", "Rol bulunamadı.");

        if (IsProtectedRole(role.Name))
        {
            return Failed(
                "ProtectedRole",
                $"{role.Name} sistem rolü pasif hâle getirilemez.");
        }

        var assignedToUser = await _context.UserRoles
            .AnyAsync(
                x => x.RoleId == role.Id,
                cancellationToken);

        if (assignedToUser)
        {
            return Failed(
                "RoleAssignedToUser",
                "Kullanıcılara atanmış bir rol pasif hâle getirilemez.");
        }

        role.Status = false;

        return await _roleManager.UpdateAsync(role);
    }

    private static bool IsProtectedRole(string? roleName)
    {
        return !string.IsNullOrWhiteSpace(roleName) &&
               ProtectedRoleNames.Contains(roleName);
    }

    private static IdentityResult Failed(string code, string description)
    {
        return IdentityResult.Failed(
            new IdentityError
            {
                Code = code,
                Description = description
            });
    }
}