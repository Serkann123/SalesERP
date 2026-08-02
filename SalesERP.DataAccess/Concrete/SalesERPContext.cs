using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SalesERP.DataAccess.Seeds;
using SalesERP.Entity.Concrete;

namespace SalesERP.DataAccess.Concrete
{
    public class SalesERPContext : IdentityDbContext<AppUser, AppRole, int>
    {
        public SalesERPContext(DbContextOptions<SalesERPContext> options) : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductEntry> ProductEntries { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }
        public DbSet<StockMovement> StockMovements { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Installment> Installments { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ENTITY CONFIGURATIONS
            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(SalesERPContext).Assembly
            );

            // SEEDS
            // Canlı ortamda yalnızca giriş ve yetkilendirme için zorunlu
            // sistem kayıtları oluşturulur. Örnek ERP verileri seed edilmez.
            var allowedSeedTypes = new[]
            {
                typeof(ErpSeedData),
                typeof(PermissionSeed),
                typeof(RolePermissionSeed)
            };

            var seedTypes = allowedSeedTypes
                .Where(t => typeof(IEntitySeed).IsAssignableFrom(t));

            foreach (var type in seedTypes)
            {
                var seedInstance = Activator.CreateInstance(type) as IEntitySeed;
                seedInstance?.Seed(modelBuilder);
            }
        }
    }
}
