using SalesERP.UI.Dtos.StockMovementDto;
using SalesERP.UI.Services.Interfaces.Infrastructure;

namespace SalesERP.UI.Services.Interfaces.Business
{
    public interface IStockMovementService : IFilteredService<ResultStockMovementDto>
    {
        Task<List<ResultStockMovementDto>> GetAllAsync();
        Task<UpdateStockMovementDto?> GetByIdAsync(int id);
        Task<(bool ok, HttpResponseMessage? response)> CreateAsync(CreateStockMovementDto createStockMovementDto);
        Task<(bool ok, HttpResponseMessage? response)> UpdateAsync(UpdateStockMovementDto updateStockMovementDto);
        Task<bool> DeleteAsync(int id);
    }
}
