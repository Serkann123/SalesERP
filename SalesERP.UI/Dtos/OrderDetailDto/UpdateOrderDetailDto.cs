using SalesERP.UI.WebHelpers;

namespace SalesERP.UI.Dtos.OrderDetailDto
{
    public class UpdateOrderDetailDto : BaseUpdateDto
    {
        [FromHashids]
        public int OrderDetailId { get; set; }
        public int? OrderId { get; set; }
        public int? ProductId { get; set; }
        public int? Quantity { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? TotalPrice { get; set; }
    }
}
