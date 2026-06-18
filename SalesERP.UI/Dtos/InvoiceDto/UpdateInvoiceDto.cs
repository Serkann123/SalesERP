using SalesERP.UI.WebHelpers;

namespace SalesERP.UI.Dtos.InvoiceDto
{
    public class UpdateInvoiceDto
    {
        [FromHashids]
        public int InvoiceId { get; set; }
        public int OrderId { get; set; }
        public string InvoiceNumber { get; set; }
        public DateTime Date { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal NetAmount { get; set; }
        public string InvoiceStatus { get; set; }
        public bool Status { get; set; }
    }
}
