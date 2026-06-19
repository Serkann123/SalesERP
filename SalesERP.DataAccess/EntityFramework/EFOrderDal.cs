using Microsoft.EntityFrameworkCore;
using SalesERP.Business.Abstract;
using SalesERP.DataAccess.Concrete;
using SalesERP.DataAccess.Repositories;
using SalesERP.Entity.Concrete;

namespace SalesERP.DataAccess.EntityFramework
{
    public class EFOrderDal : GenericRepository<Order>, IOrderDal
    {
        private readonly SalesERPContext _context;

        public EFOrderDal(SalesERPContext context) : base(context)
        {
            _context = context;
        }

        public override async Task<List<Order>> GetAllAsync()
        {
            return await _context.Orders
                .Include(x => x.Customer)
                .Include(x => x.User)
                .Where(x => x.Status == true)
                .OrderBy(x => x.OrderId)
                .ToListAsync();
        }
    }
}
