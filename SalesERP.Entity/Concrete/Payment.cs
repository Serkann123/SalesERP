
using SalesERP.Entity.Abstract;

namespace SalesERP.Entity.Concrete
{
    public class Payment : IDeletable
    {
        public int PaymentId { get; set; }
        public int InvoiceId { get; set; }
        public DateTime PaymentDate { get; set; }
        public decimal Amount { get; set; }
        public string PaymentType { get; set; }
        public string Description { get; set; }
        public bool Status { get; set; }

        public Invoice Invoice { get; set; }
    }
}
