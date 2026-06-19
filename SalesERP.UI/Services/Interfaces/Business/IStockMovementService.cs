using SalesERP.UI.Dtos.StockMovementDto;
using SalesERP.UI.Services.Interfaces.Infrastructure;

namespace SalesERP.UI.Services.Interfaces.Business
{
    public interface IStockMovementService : IBaseCrudService<ResultStockMovementDto,
        CreateStockMovementDto, UpdateStockMovementDto>
    {
    }
}
