using Microsoft.EntityFrameworkCore;
using SalesERP.Business.Abstract;
using SalesERP.DataAccess.Concrete;
using SalesERP.DataAccess.Repositories;
using SalesERP.Entity.Concrete;

namespace SalesERP.DataAccess.EntityFramework
{
    public class EFPaymentDal : GenericRepository<Payment>, IPaymentDal
    {
        private readonly SalesERPContext _context;

        public EFPaymentDal(SalesERPContext context) : base(context)
        {
            _context = context;
        }

        public override async Task<List<Payment>> GetAllAsync()
        {
            return await _context.Payments
                .Include(x => x.Invoice)
                .Include(x => x.Invoice.Order.Customer)
                .Include(x => x.Invoice.Order.User)
                .Where(x => x.Status == true)
                .OrderBy(x => x.PaymentId)
                .ToListAsync();
        }
    }
}
