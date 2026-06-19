using Microsoft.EntityFrameworkCore;
using SalesERP.Business.Abstract;
using SalesERP.DataAccess.Concrete;
using SalesERP.DataAccess.Repositories;
using SalesERP.Entity.Concrete;

namespace SalesERP.DataAccess.EntityFramework
{
    public class EFInstallmentDal : GenericRepository<Installment>, IInstallmentDal
    {
        private readonly SalesERPContext _context;

        public EFInstallmentDal(SalesERPContext context) : base(context)
        {
            _context = context;
        }

        public override async Task<List<Installment>> GetAllAsync()
        {
            return await _context.Installments
                .Include(x => x.Invoice) 
                .Where(x => x.Status == true)
                .OrderBy(x => x.InstallmentId) 
                .ToListAsync();
        }
    }
}