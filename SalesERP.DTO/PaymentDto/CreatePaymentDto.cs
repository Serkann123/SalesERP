namespace SalesERP.DTO.PaymentDto
{
    public class CreatePaymentDto : BaseCreateDto
    {
        public int InvoiceId { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal Amount { get; set; }
        public string PaymentType { get; set; }
        public string Description { get; set; }
    }
}
