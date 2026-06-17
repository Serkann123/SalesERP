namespace SalesERP.UI.Dtos.InstallmentDto
{
    public class ResultInstallmentDto
    {
        public int InstallmentId { get; set; }
        public int InvoiceId { get; set; }
        public int InstallmentNumber { get; set; }
        public decimal Amount { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsPaid { get; set; }
        public string InvoiceNumber { get; set; }
    }
}
