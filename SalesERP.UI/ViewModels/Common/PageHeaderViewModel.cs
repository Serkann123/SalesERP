namespace SalesERP.UI.ViewModels.Common
{
    public class PageHeaderViewModel
    {
        public string Title { get; set; }
        public string Description { get; set; }

        public string Area { get; set; } = "FieldSales";
        public string Controller { get; set; }
        public string Action { get; set; }

        public string BackButtonTitle { get; set; } = "Geri Dön";

        // Catalog sayfasındaki müşteri adı için
        public string? CustomerName { get; set; }
        public int? CustomerId { get; set; }
    }
}