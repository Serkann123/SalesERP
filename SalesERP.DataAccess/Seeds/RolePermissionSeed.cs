using Microsoft.EntityFrameworkCore;
using SalesERP.Entity.Concrete;

namespace SalesERP.DataAccess.Seeds;

public class RolePermissionSeed : IEntitySeed
{
    public void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RolePermission>().HasData(
            Enumerable.Range(1, 51)
                .Select(permissionId => new RolePermission
                {
                    RoleId = 1,
                    PermissionId = permissionId
                }));
    }
}
