using SalesERP.UI.Dtos.OrderDto;
using SalesERP.UI.Services.Interfaces.Infrastructure;

namespace SalesERP.UI.Services.Interfaces.Business
{
    public interface IOrderService : IBaseCrudService<ResultOrderDto,
        CreateOrderDto, UpdateOrderDto>
    {
    }
}
