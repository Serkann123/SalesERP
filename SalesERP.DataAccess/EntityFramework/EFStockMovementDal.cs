using Microsoft.EntityFrameworkCore;
using SalesERP.Business.Abstract;
using SalesERP.DataAccess.Concrete;
using SalesERP.DataAccess.Repositories;
using SalesERP.Entity.Concrete;

namespace SalesERP.DataAccess.EntityFramework
{
    public class EFStockMovementDal : GenericRepository<StockMovement>, IStockMovementDal
    {
        private readonly SalesERPContext _context;

        public EFStockMovementDal(SalesERPContext context) : base(context)
        {
            _context = context;
        }

        public override async Task<List<StockMovement>> GetAllAsync()
        {
            return await _context.StockMovements
                .Include(x => x.Product)
                .Where(x => x.Status == true)
                .OrderBy(x => x.StockMovementId)
                .ToListAsync();
        }
    }
}