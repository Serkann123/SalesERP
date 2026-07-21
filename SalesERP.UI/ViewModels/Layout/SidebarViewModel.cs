namespace SalesERP.UI.ViewModels.Layout
{
    public class SidebarViewModel
    {
        public bool CanViewCategories { get; set; }
        public bool CanViewProducts { get; set; }
        public bool CanViewCustomers { get; set; }
        public bool CanAccessFieldSales { get; set; }

        public bool CanViewOrders { get; set; }
        public bool CanViewOrderDetails { get; set; }
        public bool CanViewInvoices { get; set; }
        public bool CanViewPayments { get; set; }
        public bool CanViewInstallments { get; set; }

        public bool CanViewProductEntries { get; set; }
        public bool CanViewStockMovements { get; set; }

        public bool CanViewUsers { get; set; }
        public bool CanViewRoles { get; set; }
        public bool CanManageRestore { get; set; }

        public bool ShowSalesSection =>
            CanViewCategories || CanViewProducts || CanViewCustomers || CanAccessFieldSales;

        public bool ShowFinanceSection =>
            CanViewOrders || CanViewOrderDetails || CanViewInvoices ||
            CanViewPayments || CanViewInstallments;

        public bool ShowStockSection =>
            CanViewProductEntries || CanViewStockMovements;

        public bool ShowSystemSection =>
            CanViewUsers || CanViewRoles || CanManageRestore;
    }
}
