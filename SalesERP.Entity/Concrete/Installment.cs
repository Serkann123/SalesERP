
using SalesERP.Entity.Abstract;

namespace SalesERP.Entity.Concrete
{
    public class Installment : IDeletable
    {
        public int InstallmentId { get; set; }
        public int InvoiceId { get; set; }
        public int InstallmentNumber { get; set; }
        public decimal Amount { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsPaid { get; set; }

        public Invoice Invoice { get; set; }
        public bool Status { get; set ; }
    }
}
