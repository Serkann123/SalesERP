
using SalesERP.Entity.Abstract;

namespace SalesERP.Entity.Concrete
{
    public class Invoice : IDeletable
    {
        public int InvoiceId { get; set; }
        public int OrderId { get; set; }
        public string InvoiceNumber { get; set; }
        public DateTime Date { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal NetAmount { get; set; }
        public string InvoiceStatus { get; set; }
        public bool Status { get; set; }

        public Order Order { get; set; }
        public List<Payment> Payments { get; set; }
        public List<Installment> Installments { get; set; }
    }
}
