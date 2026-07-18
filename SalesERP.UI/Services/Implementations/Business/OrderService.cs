using SalesERP.UI.Dtos.OrderDto;
using SalesERP.UI.Services.Implementations.Infrastructure;
using SalesERP.UI.Services.Interfaces.Business;

namespace SalesERP.UI.Services.Implementations.Business
{
    public class OrderService : BaseCrudService<ResultOrderDto, CreateOrderDto,
        UpdateOrderDto>, IOrderService
    {
        public OrderService(IHttpClientFactory httpClientFactory)
            : base(httpClientFactory, ApiEndpoints.Order)
        {
        }
    }
}
