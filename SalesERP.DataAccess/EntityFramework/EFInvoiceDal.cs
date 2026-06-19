using Microsoft.EntityFrameworkCore;
using SalesERP.Business.Abstract;
using SalesERP.DataAccess.Concrete;
using SalesERP.DataAccess.Repositories;
using SalesERP.DTO.InvoiceDto;
using SalesERP.Entity.Concrete;

namespace SalesERP.DataAccess.EntityFramework
{
    public class EFInvoiceDal : GenericRepository<Invoice>, IInvoiceDal
    {
        private readonly SalesERPContext _context;

        public EFInvoiceDal(SalesERPContext context) : base(context)
        {
            _context = context;
        }

        public override async Task<List<Invoice>> GetAllAsync()
        {
            return await _context.Invoices
                .Include(x => x.Order)
                    .ThenInclude(x => x.Customer)
                .Include(x => x.Order)
                    .ThenInclude(x => x.User)
                .Where(x => x.Status == true)
                .OrderBy(x => x.InvoiceId)
                .ToListAsync();
        }
    }
}
