using Microsoft.EntityFrameworkCore;
using SalesERP.Entity.Concrete;
using SalesERP.Entity.Enum;

namespace SalesERP.DataAccess.Seeds
{
    public class StockMovementSeed : IEntitySeed
    {
        public void Seed(ModelBuilder modelBuilder)
        {
            var openingBalances = new Dictionary<int, int>
            {
                [1] = 240, [2] = 180, [3] = 150, [4] = 120, [5] = 130,
                [6] = 160, [7] = 210, [8] = 300, [9] = 95, [10] = 110,
                [11] = 500, [12] = 260, [13] = 140, [14] = 180, [15] = 125,
                [16] = 340, [17] = 290, [18] = 260, [19] = 220, [20] = 190,
                [21] = 170, [22] = 155, [23] = 130, [24] = 145, [25] = 80,
                [26] = 220, [27] = 160, [28] = 135, [29] = 200, [30] = 190,
                [31] = 100, [32] = 90, [33] = 210, [34] = 125, [35] = 260,
                [36] = 140, [37] = 300, [38] = 175, [39] = 400, [40] = 95,
                [41] = 75, [42] = 85, [43] = 160, [44] = 150, [45] = 120,
                [46] = 70, [47] = 90, [48] = 60, [49] = 210, [50] = 180
            };

            var seedDate = new DateTime(2026, 7, 17, 0, 0, 0, DateTimeKind.Utc);

            modelBuilder.Entity<StockMovement>().HasData(
                openingBalances.Select(x => new
                {
                    StockMovementId = x.Key,
                    ProductId = x.Key,
                    MovementType = StockMovementType.OpeningBalance,
                    Quantity = x.Value,
                    Date = seedDate,
                    Description = "Stok modülü geçiş açılış bakiyesi",
                    ProductEntryId = (int?)null,
                    OrderId = (int?)null,
                    Status = true
                }));
        }
    }
}
