using SalesERP.UI.Dtos.OrderDetailDto;
using SalesERP.UI.Services.Implementations.Infrastructure;
using SalesERP.UI.Services.Interfaces.Business;

namespace SalesERP.UI.Services.Implementations.Business
{
    public class OrderDetailService : BaseCrudService<ResultOrderDetailDto, CreateOrderDetailDto,
        UpdateOrderDetailDto>, IOrderDetailService
    {
        public OrderDetailService(IHttpClientFactory httpClientFactory)
            : base(httpClientFactory, ApiEndpoints.OrderDetail)
        {
        }
    }
}
