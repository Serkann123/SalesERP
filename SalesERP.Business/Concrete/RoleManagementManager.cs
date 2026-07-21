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
        var normalizedName = _roleManager.NormalizeKey(dto.Name);

        // Önce aynı isimde aktif rol var mı kontrol et.
        var activeRoleExists = await _context.Roles
            .AnyAsync(
                x => x.NormalizedName == normalizedName && x.Status);

        if (activeRoleExists)
        {
            return Failed("DuplicateRoleName",
                $"{dto.Name} adında aktif bir rol zaten bulunmaktadır.");
        }

        // Aktif rol yoksa aynı isimde pasif rolü ara.
        var inactiveRole = await _context.Roles
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(
                x => x.NormalizedName == normalizedName &&
                     !x.Status);

        if (inactiveRole is not null)
        {
            inactiveRole.Name = dto.Name;
            inactiveRole.Description = dto.Description;
            inactiveRole.Status = true;

            return await _roleManager.UpdateAsync(inactiveRole);
        }

        // Aktif veya pasif aynı isimde rol yoksa yeni rol oluştur.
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
        var role =
            await _context.Roles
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

        if (dto.Status == false &&
            await IsAssignedToActiveUserAsync(
                role.Id,
                cancellationToken))
        {
            return Failed(
                "RoleAssignedToActiveUser",
                "Aktif kullanıcılara atanmış bir rol pasif hâle getirilemez.");
        }

        var normalizedName =
            _roleManager.NormalizeKey(
                dto.Name);

        // Güncellenen rolün kendisini hariç tut.
        var duplicateRole =
            await _context.Roles
                .IgnoreQueryFilters()
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.Id != dto.Id &&
                         x.NormalizedName ==
                         normalizedName,
                    cancellationToken);

        if (duplicateRole is not null)
        {
            return Failed(
                "DuplicateRoleName",
                duplicateRole.Status
                    ? $"{dto.Name} adında aktif bir rol zaten bulunmaktadır."
                    : $"{dto.Name} adı pasif bir role aittir. Pasif rolü yeniden aktifleştirmeniz gerekir.");
        }

        role.Name = dto.Name.Trim();
        role.Description =
            dto.Description?.Trim();

        if (dto.Status.HasValue)
        {
            role.Status =
                dto.Status.Value;
        }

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

        if (await IsAssignedToActiveUserAsync(
           role.Id,
           cancellationToken))
        {
            return Failed(
                "RoleAssignedToActiveUser",
                "Aktif kullanıcılara atanmış bir rol pasif hâle getirilemez.");
        }

        role.Status = false;

        return await _roleManager.UpdateAsync(role);
    }

    private static bool IsProtectedRole(string? roleName)
    {
        return !string.IsNullOrWhiteSpace(roleName) &&
               ProtectedRoleNames.Contains(roleName);
    }

    private Task<bool> IsAssignedToActiveUserAsync(int roleId,
   CancellationToken cancellationToken)
    {
        return (
            from user in _context.Users.AsNoTracking()
            join userRole in _context.UserRoles
                on user.Id equals userRole.UserId
            where userRole.RoleId == roleId
                  && user.Status
            select user.Id
        ).AnyAsync(cancellationToken);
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