namespace SalesERP.UI.Dtos.PaymentDto
{
    public class ResultPaymentDto
    {
        public int PaymentId { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal Amount { get; set; }
        public string PaymentType { get; set; }
        public string Description { get; set; }


        // Invoice
        public int InvoiceId { get; set; }
        public string InvoiceNumber { get; set; }
        public decimal TotalAmount { get; set; }

        // Order
        public int OrderId { get; set; }

        // Customer
        public string CustomerName { get; set; }

        // User
        public string UserName { get; set; }
    }
}
