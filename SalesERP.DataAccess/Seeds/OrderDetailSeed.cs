using Microsoft.EntityFrameworkCore;
using SalesERP.Entity.Concrete;

namespace SalesERP.DataAccess.Seeds
{
    public class OrderDetailSeed : IEntitySeed
    {
        public void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OrderDetail>().HasData(
            new { OrderDetailId = 1, OrderId = 1, ProductId = 8, Quantity = 4, UnitPrice = 89.90m, TotalPrice = 359.60m, Status = true },
            new { OrderDetailId = 2, OrderId = 2, ProductId = 15, Quantity = 5, UnitPrice = 289.90m, TotalPrice = 1449.50m, Status = true },
            new { OrderDetailId = 3, OrderId = 3, ProductId = 22, Quantity = 6, UnitPrice = 249.90m, TotalPrice = 1499.40m, Status = true },
            new { OrderDetailId = 4, OrderId = 4, ProductId = 29, Quantity = 8, UnitPrice = 119.90m, TotalPrice = 959.20m, Status = true },
            new { OrderDetailId = 5, OrderId = 5, ProductId = 36, Quantity = 10, UnitPrice = 169.90m, TotalPrice = 1699.00m, Status = true },
            new { OrderDetailId = 6, OrderId = 6, ProductId = 43, Quantity = 12, UnitPrice = 249.90m, TotalPrice = 2998.80m, Status = true },
            new { OrderDetailId = 7, OrderId = 7, ProductId = 50, Quantity = 15, UnitPrice = 69.90m, TotalPrice = 1048.50m, Status = true },
            new { OrderDetailId = 8, OrderId = 8, ProductId = 7, Quantity = 20, UnitPrice = 224.90m, TotalPrice = 4498.00m, Status = true },
            new { OrderDetailId = 9, OrderId = 9, ProductId = 14, Quantity = 3, UnitPrice = 129.90m, TotalPrice = 389.70m, Status = true },
            new { OrderDetailId = 10, OrderId = 10, ProductId = 21, Quantity = 4, UnitPrice = 219.90m, TotalPrice = 879.60m, Status = true },
            new { OrderDetailId = 11, OrderId = 11, ProductId = 28, Quantity = 5, UnitPrice = 249.90m, TotalPrice = 1249.50m, Status = true },
            new { OrderDetailId = 12, OrderId = 12, ProductId = 35, Quantity = 6, UnitPrice = 74.90m, TotalPrice = 449.40m, Status = true },
            new { OrderDetailId = 13, OrderId = 13, ProductId = 42, Quantity = 8, UnitPrice = 159.90m, TotalPrice = 1279.20m, Status = true },
            new { OrderDetailId = 14, OrderId = 14, ProductId = 49, Quantity = 10, UnitPrice = 89.90m, TotalPrice = 899.00m, Status = true },
            new { OrderDetailId = 15, OrderId = 15, ProductId = 6, Quantity = 12, UnitPrice = 139.90m, TotalPrice = 1678.80m, Status = true },
            new { OrderDetailId = 16, OrderId = 16, ProductId = 13, Quantity = 15, UnitPrice = 349.90m, TotalPrice = 5248.50m, Status = true },
            new { OrderDetailId = 17, OrderId = 17, ProductId = 20, Quantity = 20, UnitPrice = 169.90m, TotalPrice = 3398.00m, Status = true },
            new { OrderDetailId = 18, OrderId = 18, ProductId = 27, Quantity = 3, UnitPrice = 189.90m, TotalPrice = 569.70m, Status = true },
            new { OrderDetailId = 19, OrderId = 19, ProductId = 34, Quantity = 4, UnitPrice = 114.90m, TotalPrice = 459.60m, Status = true },
            new { OrderDetailId = 20, OrderId = 20, ProductId = 41, Quantity = 5, UnitPrice = 289.90m, TotalPrice = 1449.50m, Status = true },
            new { OrderDetailId = 21, OrderId = 21, ProductId = 48, Quantity = 6, UnitPrice = 199.90m, TotalPrice = 1199.40m, Status = true },
            new { OrderDetailId = 22, OrderId = 22, ProductId = 5, Quantity = 8, UnitPrice = 154.90m, TotalPrice = 1239.20m, Status = true },
            new { OrderDetailId = 23, OrderId = 23, ProductId = 12, Quantity = 10, UnitPrice = 159.90m, TotalPrice = 1599.00m, Status = false },
            new { OrderDetailId = 24, OrderId = 24, ProductId = 19, Quantity = 12, UnitPrice = 49.90m, TotalPrice = 598.80m, Status = true },
            new { OrderDetailId = 25, OrderId = 25, ProductId = 26, Quantity = 15, UnitPrice = 149.90m, TotalPrice = 2248.50m, Status = true },
            new { OrderDetailId = 26, OrderId = 26, ProductId = 33, Quantity = 20, UnitPrice = 159.90m, TotalPrice = 3198.00m, Status = true },
            new { OrderDetailId = 27, OrderId = 27, ProductId = 40, Quantity = 3, UnitPrice = 189.90m, TotalPrice = 569.70m, Status = true },
            new { OrderDetailId = 28, OrderId = 28, ProductId = 47, Quantity = 4, UnitPrice = 129.90m, TotalPrice = 519.60m, Status = true },
            new { OrderDetailId = 29, OrderId = 29, ProductId = 4, Quantity = 5, UnitPrice = 169.75m, TotalPrice = 848.75m, Status = true },
            new { OrderDetailId = 30, OrderId = 30, ProductId = 11, Quantity = 6, UnitPrice = 89.90m, TotalPrice = 539.40m, Status = true },
            new { OrderDetailId = 31, OrderId = 31, ProductId = 18, Quantity = 8, UnitPrice = 99.90m, TotalPrice = 799.20m, Status = true },
            new { OrderDetailId = 32, OrderId = 32, ProductId = 25, Quantity = 10, UnitPrice = 799.90m, TotalPrice = 7999.00m, Status = true },
            new { OrderDetailId = 33, OrderId = 33, ProductId = 32, Quantity = 12, UnitPrice = 449.90m, TotalPrice = 5398.80m, Status = true },
            new { OrderDetailId = 34, OrderId = 34, ProductId = 39, Quantity = 15, UnitPrice = 39.90m, TotalPrice = 598.50m, Status = true },
            new { OrderDetailId = 35, OrderId = 35, ProductId = 46, Quantity = 20, UnitPrice = 219.90m, TotalPrice = 4398.00m, Status = true },
            new { OrderDetailId = 36, OrderId = 36, ProductId = 3, Quantity = 3, UnitPrice = 299.50m, TotalPrice = 898.50m, Status = true },
            new { OrderDetailId = 37, OrderId = 37, ProductId = 10, Quantity = 4, UnitPrice = 285.00m, TotalPrice = 1140.00m, Status = true },
            new { OrderDetailId = 38, OrderId = 38, ProductId = 17, Quantity = 5, UnitPrice = 84.90m, TotalPrice = 424.50m, Status = true },
            new { OrderDetailId = 39, OrderId = 39, ProductId = 24, Quantity = 6, UnitPrice = 179.90m, TotalPrice = 1079.40m, Status = true },
            new { OrderDetailId = 40, OrderId = 40, ProductId = 31, Quantity = 8, UnitPrice = 299.90m, TotalPrice = 2399.20m, Status = true },
            new { OrderDetailId = 41, OrderId = 41, ProductId = 38, Quantity = 10, UnitPrice = 149.90m, TotalPrice = 1499.00m, Status = false },
            new { OrderDetailId = 42, OrderId = 42, ProductId = 45, Quantity = 12, UnitPrice = 399.90m, TotalPrice = 4798.80m, Status = true },
            new { OrderDetailId = 43, OrderId = 43, ProductId = 2, Quantity = 15, UnitPrice = 349.90m, TotalPrice = 5248.50m, Status = true },
            new { OrderDetailId = 44, OrderId = 44, ProductId = 9, Quantity = 20, UnitPrice = 215.00m, TotalPrice = 4300.00m, Status = true },
            new { OrderDetailId = 45, OrderId = 45, ProductId = 16, Quantity = 3, UnitPrice = 54.90m, TotalPrice = 164.70m, Status = true },
            new { OrderDetailId = 46, OrderId = 46, ProductId = 23, Quantity = 4, UnitPrice = 199.90m, TotalPrice = 799.60m, Status = true },
            new { OrderDetailId = 47, OrderId = 47, ProductId = 30, Quantity = 5, UnitPrice = 129.90m, TotalPrice = 649.50m, Status = true },
            new { OrderDetailId = 48, OrderId = 48, ProductId = 37, Quantity = 6, UnitPrice = 69.90m, TotalPrice = 419.40m, Status = true },
            new { OrderDetailId = 49, OrderId = 49, ProductId = 44, Quantity = 8, UnitPrice = 239.90m, TotalPrice = 1919.20m, Status = true },
            new { OrderDetailId = 50, OrderId = 50, ProductId = 1, Quantity = 10, UnitPrice = 189.90m, TotalPrice = 1899.00m, Status = true }
        );
        }
    }
}
