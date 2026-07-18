using SalesERP.UI.Dtos.StockMovementDto;
using SalesERP.UI.Services.Implementations.Infrastructure;
using SalesERP.UI.Services.Interfaces.Business;

namespace SalesERP.UI.Services.Implementations.Business
{
    public class StockMovementService : BaseCrudService<ResultStockMovementDto, CreateStockMovementDto,
        UpdateStockMovementDto>, IStockMovementService
    {
        public StockMovementService(IHttpClientFactory httpClientFactory)
            : base(httpClientFactory, ApiEndpoints.StockMovement)
        {
        }
    }
}
