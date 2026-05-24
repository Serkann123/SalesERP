using SalesERP.UI.Dtos.StockMovementDto;

namespace SalesERP.UI.Services.Interfaces.Business
{
    public interface IStockMovementService
    {
        Task<List<ResultStockMovementDto>> GetAllAsync();
        Task<UpdateStockMovementDto?> GetByIdAsync(int id);
        Task<bool> CreateAsync(CreateStockMovementDto createStockMovementDto);
        Task<bool> UpdateAsync(UpdateStockMovementDto updateStockMovementDto);
        Task<bool> DeleteAsync(int id);
    }
}
