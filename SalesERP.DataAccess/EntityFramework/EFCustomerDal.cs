using Microsoft.EntityFrameworkCore;
using SalesERP.Business.Abstract;
using SalesERP.DataAccess.Concrete;
using SalesERP.DataAccess.Repositories;
using SalesERP.Entity.Concrete;

namespace SalesERP.DataAccess.EntityFramework
{
    public class EFCustomerDal
        : GenericRepository<Customer>, ICustomerDal
    {
        private readonly SalesERPContext _context;

        public EFCustomerDal(SalesERPContext context)
            : base(context)
        {
            _context = context;
        }

        public async Task<bool> ExistsByPhoneAsync(string phone,int? excludedCustomerId = null)
        {
            var normalizedPhone = NormalizePhone(phone);

            var query = _context.Customers
                .Where(x => x.Phone == normalizedPhone);

            if (excludedCustomerId.HasValue)
            {
                query = query.Where(x =>
                    x.CustomerId != excludedCustomerId.Value);
            }

            return await query.AnyAsync();
        }

        private static string NormalizePhone(string phone)
        {
            return new string(
                phone.Where(char.IsDigit).ToArray());
        }
    }
}