using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SalesERP.Business.Abstract;
using SalesERP.DataAccess.Concrete;
using SalesERP.DTO.UserDto;
using SalesERP.Entity.Concrete;
using SalesERP.Shared.Utilities;

namespace SalesERP.Business.Concrete;

public class UserManagementManager
    : IUserManagementService
{
    private const string AdminRoleName = "Admin";

    private readonly UserManager<AppUser> _userManager;
    private readonly RoleManager<AppRole> _roleManager;
    private readonly SalesERPContext _context;

    public UserManagementManager(
        UserManager<AppUser> userManager,
        RoleManager<AppRole> roleManager,
        SalesERPContext context)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _context = context;
    }

    public IQueryable<AppUser> GetQuery()
    {
        return _userManager.Users
            .AsNoTracking()
            .OrderBy(x => x.UserName);
    }

    public Task<AppUser?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
            return Task.FromResult<AppUser?>(null);

        return _context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);
    }

    public Task<string?> GetRoleNameAsync(
        int userId,
        CancellationToken cancellationToken)
    {
        return (
            from userRole in _context.UserRoles
            join role in _context.Roles
                on userRole.RoleId equals role.Id
            where userRole.UserId == userId
            select role.Name
        ).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Dictionary<int, string?>>
        GetRoleNamesAsync(
            IEnumerable<int> userIds,
            CancellationToken cancellationToken)
    {
        var idList = userIds
            .Distinct()
            .ToList();

        if (idList.Count == 0)
            return [];

        var userRoles = await (
            from userRole in _context.UserRoles
            join role in _context.Roles
                on userRole.RoleId equals role.Id
            where idList.Contains(userRole.UserId)
            select new
            {
                userRole.UserId,
                RoleName = role.Name
            })
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return userRoles
            .GroupBy(x => x.UserId)
            .ToDictionary(
                x => x.Key,
                x => x.Select(y => y.RoleName)
                    .FirstOrDefault());
    }

    public async Task<(IdentityResult Result, int? UserId)>
     CreateAsync(
         CreateUserDto dto,
         CancellationToken cancellationToken)
    {
        var roleValidation =
            await ValidateRoleAsync(dto.RoleName);

        if (!roleValidation.Succeeded)
            return (roleValidation, null);

        var normalizedUserName =
            _userManager.NormalizeName(
                dto.UserName);

        var existingUser =
            await _context.Users
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(
                    x => x.NormalizedUserName ==
                         normalizedUserName,
                    cancellationToken);

        if (existingUser is not null &&
            existingUser.Status)
        {
            return (
                Failed(
                    "DuplicateUserName",
                    $"{dto.UserName} kullanıcı adı aktif bir kullanıcı tarafından kullanılıyor."),
                null);
        }

        await using var transaction =
            await _context.Database
                .BeginTransactionAsync(
                    cancellationToken);

        // Aynı kullanıcı adına sahip pasif kullanıcı varsa
        // yeni kullanıcı oluşturulmaz.
        if (existingUser is not null)
        {
            existingUser.Name = dto.Name!;
            existingUser.Surname = dto.Surname!;
            existingUser.UserName = dto.UserName;
            existingUser.PhoneNumber =
                PhoneNumberUtility.Normalize(
                    dto.PhoneNumber);
            existingUser.ImageUrl = dto.ImageUrl;
            existingUser.Email = dto.Email;
            existingUser.Status = true;
            existingUser.SecurityStamp =
                Guid.NewGuid().ToString();

            var updateResult =
                await _userManager.UpdateAsync(
                    existingUser);

            if (!updateResult.Succeeded)
            {
                await transaction.RollbackAsync(
                    cancellationToken);

                return (updateResult, null);
            }

            // Pasif kullanıcının eski parolası yerine
            // formda girilen parola atanır.
            var resetToken =
                await _userManager
                    .GeneratePasswordResetTokenAsync(
                        existingUser);

            var passwordResult =
                await _userManager.ResetPasswordAsync(
                    existingUser,
                    resetToken,
                    dto.Password!);

            if (!passwordResult.Succeeded)
            {
                await transaction.RollbackAsync(
                    cancellationToken);

                return (passwordResult, null);
            }

            // Eski rol bağlantıları pasif rol filtresinden
            // etkilenmemesi için doğrudan temizlenir.
            await _context.UserRoles
                .Where(x =>
                    x.UserId == existingUser.Id)
                .ExecuteDeleteAsync(
                    cancellationToken);

            var addRoleResult =
                await _userManager.AddToRoleAsync(
                    existingUser,
                    dto.RoleName!);

            if (!addRoleResult.Succeeded)
            {
                await transaction.RollbackAsync(
                    cancellationToken);

                return (addRoleResult, null);
            }

            await transaction.CommitAsync(
                cancellationToken);

            return (
                IdentityResult.Success,
                existingUser.Id);
        }

        var user = new AppUser
        {
            Name = dto.Name!,
            Surname = dto.Surname!,
            UserName = dto.UserName,
            PhoneNumber =
                PhoneNumberUtility.Normalize(
                    dto.PhoneNumber),
            ImageUrl = dto.ImageUrl,
            Email = dto.Email,
            Status = true
        };

        var createResult =
            await _userManager.CreateAsync(
                user,
                dto.Password!);

        if (!createResult.Succeeded)
        {
            await transaction.RollbackAsync(
                cancellationToken);

            return (createResult, null);
        }

        var roleResult =
            await _userManager.AddToRoleAsync(
                user,
                dto.RoleName!);

        if (!roleResult.Succeeded)
        {
            await transaction.RollbackAsync(
                cancellationToken);

            return (roleResult, null);
        }

        await transaction.CommitAsync(
            cancellationToken);

        return (
            IdentityResult.Success,
            user.Id);
    }

    public async Task<IdentityResult> UpdateAsync(
     UpdateUserDto dto,
     int currentUserId,
     CancellationToken cancellationToken)
    {
        var user =
            await _context.Users
                .FirstOrDefaultAsync(
                    x => x.Id == dto.Id,
                    cancellationToken);

        if (user is null)
        {
            return Failed(
                "UserNotFound",
                "Kullanıcı bulunamadı.");
        }

        var roleValidation =
            await ValidateRoleAsync(dto.RoleName);

        if (!roleValidation.Succeeded)
            return roleValidation;

        var normalizedUserName =
            _userManager.NormalizeName(
                dto.UserName);

        // Kendi kullanıcısını hariç tutarak
        // aktif ve pasif bütün kullanıcıları kontrol et.
        var duplicateUser =
            await _context.Users
                .IgnoreQueryFilters()
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.Id != dto.Id &&
                         x.NormalizedUserName ==
                         normalizedUserName,
                    cancellationToken);

        if (duplicateUser is not null)
        {
            return Failed(
                "DuplicateUserName",
                duplicateUser.Status
                    ? $"{dto.UserName} kullanıcı adı aktif bir kullanıcı tarafından kullanılıyor."
                    : $"{dto.UserName} kullanıcı adı pasif bir kullanıcıya aittir. Pasif kullanıcıyı yeniden aktifleştirmeniz gerekir.");
        }

        var currentRoles =
            await _userManager.GetRolesAsync(user);

        var roleChanged =
            currentRoles.Count != 1 ||
            !string.Equals(
                currentRoles.FirstOrDefault(),
                dto.RoleName,
                StringComparison.OrdinalIgnoreCase);

        var userIsAdmin =
            currentRoles.Contains(
                AdminRoleName,
                StringComparer.OrdinalIgnoreCase);

        var deactivatingUser =
            dto.Status == false;

        var removingAdminRole =
            userIsAdmin &&
            roleChanged &&
            !string.Equals(
                dto.RoleName,
                AdminRoleName,
                StringComparison.OrdinalIgnoreCase);

        if (deactivatingUser &&
            user.Id == currentUserId)
        {
            return Failed(
                "CurrentUserCannotBeDeactivated",
                "Kendi hesabınızı pasif hâle getiremezsiniz.");
        }

        if (userIsAdmin &&
            (deactivatingUser || removingAdminRole) &&
            await IsLastActiveAdminAsync(
                user.Id,
                cancellationToken))
        {
            return Failed(
                deactivatingUser
                    ? "LastAdminCannotBeDeactivated"
                    : "LastAdminRoleCannotBeChanged",
                deactivatingUser
                    ? "Sistemdeki son aktif Admin kullanıcısı pasif hâle getirilemez."
                    : "Sistemdeki son aktif Admin kullanıcısının rolü değiştirilemez.");
        }

        await using var transaction =
            await _context.Database
                .BeginTransactionAsync(
                    cancellationToken);

        user.Name = dto.Name!;
        user.Surname = dto.Surname!;
        user.UserName = dto.UserName;
        user.PhoneNumber =
            PhoneNumberUtility.Normalize(
                dto.PhoneNumber);
        user.ImageUrl = dto.ImageUrl;
        user.Email = dto.Email;

        if (dto.Status.HasValue)
        {
            user.Status =
                dto.Status.Value;
        }

        var updateResult =
            await _userManager.UpdateAsync(user);

        if (!updateResult.Succeeded)
        {
            await transaction.RollbackAsync(
                cancellationToken);

            return updateResult;
        }

        if (!string.IsNullOrWhiteSpace(
                dto.Password))
        {
            var resetToken =
                await _userManager
                    .GeneratePasswordResetTokenAsync(
                        user);

            var passwordResult =
                await _userManager.ResetPasswordAsync(
                    user,
                    resetToken,
                    dto.Password);

            if (!passwordResult.Succeeded)
            {
                await transaction.RollbackAsync(
                    cancellationToken);

                return passwordResult;
            }
        }

        if (roleChanged)
        {
            // GetRolesAsync pasif rolleri göremeyebilir.
            // Bu yüzden ilişki doğrudan silinir.
            await _context.UserRoles
                .Where(x =>
                    x.UserId == user.Id)
                .ExecuteDeleteAsync(
                    cancellationToken);

            var addRoleResult =
                await _userManager.AddToRoleAsync(
                    user,
                    dto.RoleName!);

            if (!addRoleResult.Succeeded)
            {
                await transaction.RollbackAsync(
                    cancellationToken);

                return addRoleResult;
            }

            // Rol değişikliğinden sonra eski access token
            // kullanılmaya devam edemesin.
            await _userManager
                .UpdateSecurityStampAsync(user);
        }

        await transaction.CommitAsync(
            cancellationToken);

        return IdentityResult.Success;
    }

    public async Task<IdentityResult> DeleteAsync(
        int id,
        int currentUserId,
        CancellationToken cancellationToken)
    {
        if (id == currentUserId)
        {
            return Failed(
                "CurrentUserCannotBeDeactivated",
                "Kendi hesabınızı pasif hâle getiremezsiniz.");
        }

        var user = await _context.Users
            .FirstOrDefaultAsync(
                x => x.Id == id,
                cancellationToken);

        if (user is null)
        {
            return Failed(
                "UserNotFound",
                "Kullanıcı bulunamadı.");
        }

        if (await _userManager.IsInRoleAsync(
                user,
                AdminRoleName) &&
            await IsLastActiveAdminAsync(
                user.Id,
                cancellationToken))
        {
            return Failed(
                "LastAdminCannotBeDeactivated",
                "Sistemdeki son aktif Admin kullanıcısı pasif hâle getirilemez.");
        }

        user.Status = false;
        user.SecurityStamp =
            Guid.NewGuid().ToString();

        return await _userManager.UpdateAsync(user);
    }

    private async Task<IdentityResult>
        ValidateRoleAsync(string? roleName)
    {
        if (string.IsNullOrWhiteSpace(roleName))
        {
            return Failed(
                "RoleName",
                "Rol seçimi zorunludur.");
        }

        if (!await _roleManager
                .RoleExistsAsync(roleName))
        {
            return Failed(
                "RoleName",
                "Seçilen rol bulunamadı.");
        }

        return IdentityResult.Success;
    }

    private async Task<bool>
        IsLastActiveAdminAsync(
            int userId,
            CancellationToken cancellationToken)
    {
        var adminRoleId = await _context.Roles
            .Where(x => x.Name == AdminRoleName)
            .Select(x => (int?)x.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (!adminRoleId.HasValue)
            return false;

        var targetIsAdmin =
            await _context.UserRoles.AnyAsync(
                x => x.UserId == userId &&
                     x.RoleId == adminRoleId.Value,
                cancellationToken);

        if (!targetIsAdmin)
            return false;

        var activeAdminCount = await (
            from user in _context.Users
            join userRole in _context.UserRoles
                on user.Id equals userRole.UserId
            where userRole.RoleId ==
                  adminRoleId.Value
            select user.Id
        ).CountAsync(cancellationToken);

        return activeAdminCount <= 1;
    }

    private static IdentityResult Failed(
        string code,
        string description)
    {
        return IdentityResult.Failed(
            new IdentityError
            {
                Code = code,
                Description = description
            });
    }
}