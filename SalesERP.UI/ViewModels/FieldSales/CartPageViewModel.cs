namespace SalesERP.UI.ViewModels.FieldSales
{
    public class CartPageViewModel
    {
        public CartCustomerViewModel Customer { get; set; } = new();

        public string DeliveryAddress { get; set; }
    }
}