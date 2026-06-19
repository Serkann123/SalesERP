namespace SalesERP.UI.Dtos.InvoiceDto
{
    public class ResultInvoiceDto
    {
        public int InvoiceId { get; set; }

        public string InvoiceNumber { get; set; }
        public DateTime Date { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal NetAmount { get; set; }
        public string InvoiceStatus { get; set; }

        // Customer
        public string CustomerName { get; set; }

        // User
        public string UserName { get; set; }
    }
}
