namespace SalesERP.DTO.InstallmentDto
{
    public class UpdateInstallmentDto
    {
        public int InstallmentId { get; set; }
        public int? InvoiceId { get; set; }
        public int? InstallmentNumber { get; set; }
        public decimal? Amount { get; set; }
        public DateTime? DueDate { get; set; }
        public bool IsPaid { get; set; }
        public bool Status { get; set; }
    }
}
