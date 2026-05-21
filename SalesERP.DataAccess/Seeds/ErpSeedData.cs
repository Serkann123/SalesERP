using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SalesERP.Entity.Concrete;

namespace SalesERP.DataAccess.Seeds
{
    public static class ErpSeedData
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            // ROLES
            modelBuilder.Entity<AppRole>().HasData(

                new AppRole
                {
                    Id = 1,
                    Name = "Admin",
                    NormalizedName = "ADMIN",
                    Description = "ERP sistemindeki tüm modüller üzerinde tam kontrol sağlar."
                },

                new AppRole
                {
                    Id = 5,
                    Name = "Manager",
                    NormalizedName = "MANAGER",
                    Description = "Sistemi yönetir ve tüm verileri görür."
                },

                new AppRole
                {
                    Id = 6,
                    Name = "SalesRepresentative",
                    NormalizedName = "SALESREPRESENTATIVE",
                    Description = "Müşterilerden sipariş oluşturur."
                },

                new AppRole
                {
                    Id = 7,
                    Name = "WarehouseOfficer",
                    NormalizedName = "WAREHOUSEOFFICER",
                    Description = "Stok ve ürün hareketlerini yönetir."
                },

                new AppRole
                {
                    Id = 8,
                    Name = "PurchasingOfficer",
                    NormalizedName = "PURCHASINGOFFICER",
                    Description = "Tedarikçilerden ürün alımı yapar."
                },

                new AppRole
                {
                    Id = 9,
                    Name = "AccountingOfficer",
                    NormalizedName = "ACCOUNTINGOFFICER",
                    Description = "Fatura, ödeme ve kasa işlemlerini yönetir."
                }
            );

            var passwordHasher = new PasswordHasher<AppUser>();

            // USERS

            var adminUser = new AppUser
            {
                Id = 1,
                Name = "System",
                Surname = "Admin",
                UserName = "admin",
                NormalizedUserName = "ADMIN",
                Email = "admin@saleserp.com",
                NormalizedEmail = "ADMIN@SALESERP.COM",
                EmailConfirmed = true,
                SecurityStamp = Guid.NewGuid().ToString()
            };

            adminUser.PasswordHash =
                passwordHasher.HashPassword(adminUser, "Admin123*");


            var managerUser = new AppUser
            {
                Id = 2,
                Name = "Manager",
                Surname = "User",
                UserName = "manager",
                NormalizedUserName = "MANAGER",
                Email = "manager@saleserp.com",
                NormalizedEmail = "MANAGER@SALESERP.COM",
                EmailConfirmed = true,
                SecurityStamp = Guid.NewGuid().ToString()
            };

            managerUser.PasswordHash =
                passwordHasher.HashPassword(managerUser, "Manager123*");


            var salesUser = new AppUser
            {
                Id = 3,
                Name = "Sales",
                Surname = "Representative",
                UserName = "sales",
                NormalizedUserName = "SALES",
                Email = "sales@saleserp.com",
                NormalizedEmail = "SALES@SALESERP.COM",
                EmailConfirmed = true,
                SecurityStamp = Guid.NewGuid().ToString()
            };

            salesUser.PasswordHash =
                passwordHasher.HashPassword(salesUser, "Sales123*");


            var warehouseUser = new AppUser
            {
                Id = 4,
                Name = "Warehouse",
                Surname = "Officer",
                UserName = "warehouse",
                NormalizedUserName = "WAREHOUSE",
                Email = "warehouse@saleserp.com",
                NormalizedEmail = "WAREHOUSE@SALESERP.COM",
                EmailConfirmed = true,
                SecurityStamp = Guid.NewGuid().ToString()
            };

            warehouseUser.PasswordHash =
                passwordHasher.HashPassword(warehouseUser, "Warehouse123*");


            var purchasingUser = new AppUser
            {
                Id = 5,
                Name = "Purchasing",
                Surname = "Officer",
                UserName = "purchasing",
                NormalizedUserName = "PURCHASING",
                Email = "purchasing@saleserp.com",
                NormalizedEmail = "PURCHASING@SALESERP.COM",
                EmailConfirmed = true,
                SecurityStamp = Guid.NewGuid().ToString()
            };

            purchasingUser.PasswordHash =
                passwordHasher.HashPassword(purchasingUser, "Purchasing123*");


            var accountingUser = new AppUser
            {
                Id = 6,
                Name = "Accounting",
                Surname = "Officer",
                UserName = "accounting",
                NormalizedUserName = "ACCOUNTING",
                Email = "accounting@saleserp.com",
                NormalizedEmail = "ACCOUNTING@SALESERP.COM",
                EmailConfirmed = true,
                SecurityStamp = Guid.NewGuid().ToString()
            };

            accountingUser.PasswordHash =
                passwordHasher.HashPassword(accountingUser, "Accounting123*");


            modelBuilder.Entity<AppUser>().HasData(
                adminUser,
                managerUser,
                salesUser,
                warehouseUser,
                purchasingUser,
                accountingUser
            );

            // USER ROLES

            modelBuilder.Entity<IdentityUserRole<int>>().HasData(

                new IdentityUserRole<int>
                {
                    UserId = 1,
                    RoleId = 1
                },

                new IdentityUserRole<int>
                {
                    UserId = 2,
                    RoleId = 5
                },

                new IdentityUserRole<int>
                {
                    UserId = 3,
                    RoleId = 6
                },

                new IdentityUserRole<int>
                {
                    UserId = 4,
                    RoleId = 7
                },

                new IdentityUserRole<int>
                {
                    UserId = 5,
                    RoleId = 8
                },

                new IdentityUserRole<int>
                {
                    UserId = 6,
                    RoleId = 9
                }
            );
        }
    }
}