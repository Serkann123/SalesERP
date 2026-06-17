using SalesERP.Business.Abstract;
using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Concrete
{
    public class InstallmentManager : IInstallmentService
    {
        private readonly IInstallmentDal _installmentDal;
        public InstallmentManager(IInstallmentDal installmentDal)
        {
            _installmentDal = installmentDal;
        }

        IGenericDal<Installment> IGenericService<Installment>.GenericDal => _installmentDal;

        public async Task TCreateAsync(Installment entity)
        {
            await _installmentDal.CreateAsync(entity);
        }

        public async Task TDeleteAsync(Installment entity)
        {
            await _installmentDal.DeleteAsync(entity);
        }

        public async Task<List<Installment>> TGetAllAsync()
        {
            return await _installmentDal.GetAllAsync();
        }

        public async Task<Installment> TGetByIdAsync(int id)
        {
            return await _installmentDal.GetByIdAsync(id);
        }

        public async Task TUpdateAsync(Installment entity)
        {
            await _installmentDal.UpdateAsync(entity);
        }
    }
}
