using SalesERP.Business.Abstract;
using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Concrete
{
    public class InvoiceManager : GenericManager<Invoice>, IInvoiceService
    {
        public InvoiceManager(IInvoiceDal invoiceDal) : base(invoiceDal)
        {
        }
    }
}
