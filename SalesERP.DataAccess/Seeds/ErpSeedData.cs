using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SalesERP.Entity.Concrete;

namespace SalesERP.DataAccess.Seeds;

public class ErpSeedData : IEntitySeed
{
    public void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppRole>().HasData(new AppRole
        {
            Id = 1,
            Name = "Admin",
            NormalizedName = "ADMIN",
            Description = "ERP sistemindeki tüm modüller üzerinde tam kontrol sağlar.",
            Status = true
        });

        modelBuilder.Entity<AppUser>().HasData(new AppUser
        {
            Id = 1,
            Name = "System",
            Surname = "Admin",
            UserName = "admin",
            NormalizedUserName = "ADMIN",
            Email = "admin@saleserp.com",
            NormalizedEmail = "ADMIN@SALESERP.COM",
            EmailConfirmed = true,
            PasswordHash = "AQAAAAIAAYagAAAAELS6uiV+OPoPgJNQNGg1yL+bpwt21JAWwAdcrJarSEIOUFugNzWy8NI80bXZ5qdhDA==",
            SecurityStamp = "410585ba-efec-464c-8403-376525e97799",
            ConcurrencyStamp = "bf81c3a9-3883-46cb-9b32-8f1224774c4f",
            Status = true
        });

        modelBuilder.Entity<IdentityUserRole<int>>().HasData(
            new IdentityUserRole<int>
            {
                UserId = 1,
                RoleId = 1
            });
    }
}