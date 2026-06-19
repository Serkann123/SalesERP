namespace SalesERP.DTO.InstallmentDto
{
    public class CreateInstallmentDto : BaseCreateDto
    {
        public int InvoiceId { get; set; }
        public int? InstallmentNumber { get; set; }
        public decimal? Amount { get; set; }
        public DateTime? DueDate { get; set; }
        public bool IsPaid { get; set; }
    }
}
