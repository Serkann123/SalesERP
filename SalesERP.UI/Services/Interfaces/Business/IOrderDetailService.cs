using SalesERP.UI.Dtos.OrderDetailDto;
using SalesERP.UI.Services.Interfaces.Infrastructure;

namespace SalesERP.UI.Services.Interfaces.Business
{
    public interface IOrderDetailService : IBaseCrudService<ResultOrderDetailDto,
        CreateOrderDetailDto, UpdateOrderDetailDto>
    {
      
    }
}
