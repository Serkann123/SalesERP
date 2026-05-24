using SalesERP.UI.Dtos.OrderDto;

namespace SalesERP.UI.Services.Interfaces.Business
{
    public interface IOrderService
    {
        Task<List<ResultOrderDto>> GetAllAsync();
        Task<UpdateOrderDto?> GetByIdAsync(int id);
        Task<bool> CreateAsync(CreateOrderDto createOrderDto);
        Task<bool> UpdateAsync(UpdateOrderDto updateOrderDto);
        Task<bool> DeleteAsync(int id);
    }
}
