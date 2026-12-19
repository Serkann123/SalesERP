using SalesERP.UI.Dtos.OrderDto;
using SalesERP.UI.Dtos.ProductDto;

namespace SalesERP.UI.ViewModels.Common
{
    public class AdminDashboardViewModel
    {
        public int TotalOrders { get; set; }
        public int TotalProducts { get; set; }
        public int TotalCustomers { get; set; }
        public int TotalInvoices { get; set; }

        public IReadOnlyList<ResultOrderDto> RecentOrders { get; set; } = [];
        public IReadOnlyList<ResultProductDto> LowStockProducts { get; set; } = [];
    }
}
