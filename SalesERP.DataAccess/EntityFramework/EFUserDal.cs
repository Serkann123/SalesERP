using SalesERP.Business.Abstract;
using SalesERP.DataAccess.Concrete;
using SalesERP.DataAccess.Repositories;
using SalesERP.Entity.Concrete;

namespace SalesERP.DataAccess.EntityFramework
{
    public class EFUserDal : GenericRepository<User>, IUserDal
    {
        public EFUserDal(SalesERPContext context) : base(context)
        {
        }
    }
}
