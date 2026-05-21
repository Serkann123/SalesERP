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

        public DbSet<AppUser> AppUsers { get; set; }
        public DbSet<AppRole> AppRoles { get; set; }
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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // SEEDS
            ErpSeedData.Seed(modelBuilder);
            CategorySeed.Seed(modelBuilder);
            CustomerSeed.Seed(modelBuilder);
            ProductSeed.Seed(modelBuilder);
            ProductEntrySeed.Seed(modelBuilder);
            OrderSeed.Seed(modelBuilder);
            OrderDetailSeed.Seed(modelBuilder);
            StockMovementSeed.Seed(modelBuilder);
            InvoiceSeed.Seed(modelBuilder);
            PaymentSeed.Seed(modelBuilder);
            InstallmentSeed.Seed(modelBuilder);
        }
    }
}
