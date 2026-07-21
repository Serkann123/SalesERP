using Microsoft.EntityFrameworkCore;
using SalesERP.Business.Abstract;
using SalesERP.DataAccess.Concrete;
using SalesERP.DataAccess.Repositories;
using SalesERP.Entity.Concrete;

namespace SalesERP.DataAccess.EntityFramework
{
    public class EFOrderDetailDal : GenericRepository<OrderDetail>, IOrderDetailDal
    {
        private readonly SalesERPContext _context;

        public EFOrderDetailDal(SalesERPContext context) : base(context)
        {
            _context = context;
        }

        // 1. Tüm listeleme işlemleri için include eklenmiş hali
        public override async Task<List<OrderDetail>> GetAllAsync()
        {
            return await _context.OrderDetails
                .Include(x => x.Product)
                .Include(x => x.Order)
                    .ThenInclude(o => o.Customer)
                .Include(x => x.Order)
                    .ThenInclude(o => o.User)
                .Where(x => x.Status == true)
                .OrderBy(x => x.OrderDetailId)
                .ToListAsync();
        }
    }
}