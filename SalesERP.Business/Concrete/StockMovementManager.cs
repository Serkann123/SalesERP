using SalesERP.Business.Abstract;
using SalesERP.Entity.Concrete;

namespace SalesERP.Business.Concrete
{
    public class StockMovementManager : IStockMovementService
    {
        private readonly IStockMovementDal _stockMovementDal;
        public StockMovementManager(IStockMovementDal stockMovementDal)
        {
            _stockMovementDal = stockMovementDal;
        }

        IGenericDal<StockMovement> IGenericService<StockMovement>.GenericDal => _stockMovementDal;
        public async Task TCreateAsync(StockMovement entity)
        {
            await _stockMovementDal.CreateAsync(entity);
        }

        public async Task TDeleteAsync(StockMovement entity)
        {
            await _stockMovementDal.DeleteAsync(entity);
        }

        public async Task<List<StockMovement>> TGetAllAsync()
        {
            return await _stockMovementDal.GetAllAsync();
        }

        public async Task<StockMovement> TGetByIdAsync(int id)
        {
            return await _stockMovementDal.GetByIdAsync(id);
        }

        public async Task TUpdateAsync(StockMovement entity)
        {
            await _stockMovementDal.UpdateAsync(entity);
        }
    }
}
