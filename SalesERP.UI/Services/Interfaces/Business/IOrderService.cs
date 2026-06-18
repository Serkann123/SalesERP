using SalesERP.UI.Dtos.OrderDto;
using SalesERP.UI.Services.Interfaces.Infrastructure;

namespace SalesERP.UI.Services.Interfaces.Business
{
    public interface IOrderService : IFilteredService<ResultOrderWithCustomerDto>
    {
        Task<List<ResultOrderDto>> GetAllAsync();
        Task<UpdateOrderDto?> GetByIdAsync(int id);
        Task<(bool ok, HttpResponseMessage? response)> CreateAsync(CreateOrderDto createOrderDto);
        Task<(bool ok, HttpResponseMessage? response)> UpdateAsync(UpdateOrderDto updateOrderDto);
        Task<bool> DeleteAsync(int id);
    }
}
