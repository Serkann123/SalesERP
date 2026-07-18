using Microsoft.AspNetCore.Identity;
using SalesERP.DTO.UserDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Abstract;

public interface IUserManagementService
{
    IQueryable<AppUser> GetQuery();

    Task<AppUser?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<string?> GetRoleNameAsync(
        int userId,
        CancellationToken cancellationToken);

    Task<Dictionary<int, string?>> GetRoleNamesAsync(
        IEnumerable<int> userIds,
        CancellationToken cancellationToken);

    Task<(IdentityResult Result, int? UserId)> CreateAsync(
        CreateUserDto dto,
        CancellationToken cancellationToken);

    Task<IdentityResult> UpdateAsync(
        UpdateUserDto dto,
        int currentUserId,
        CancellationToken cancellationToken);

    Task<IdentityResult> DeleteAsync(
        int id,
        int currentUserId,
        CancellationToken cancellationToken);
}