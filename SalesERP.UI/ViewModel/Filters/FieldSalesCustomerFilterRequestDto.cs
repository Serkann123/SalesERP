using SalesERP.UI.ViewModel.Comon;

namespace SalesERP.UI.ViewModel.Filters
{
    public class FieldSalesCustomerFilterRequestDto: BaseFilterRequest
    {
        public string? City { get; set; }
        public string? District { get; set; }
    }
}
