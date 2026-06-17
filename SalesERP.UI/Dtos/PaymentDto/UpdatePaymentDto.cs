using SalesERP.UI.WebHelpers;

namespace SalesERP.UI.Dtos.PaymentDto
{
    public class UpdatePaymentDto
    {
        [FromHashids]
        public int PaymentId { get; set; }
        public int InvoiceId { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal Amount { get; set; }
        public string PaymentType { get; set; }
        public string Description { get; set; }
        public bool Status { get; set; }
    }
}
