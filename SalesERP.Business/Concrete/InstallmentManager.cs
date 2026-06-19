using SalesERP.Business.Abstract;
using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Concrete
{
    public class InstallmentManager : GenericManager<Installment>, IInstallmentService
    {
        public InstallmentManager(IInstallmentDal installmentDal) : base(installmentDal)
        {
        }
    }
}
