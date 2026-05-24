using SalesERP.UI.Dtos.OrderDetailDto;

namespace SalesERP.UI.Services.Interfaces.Business
{
    public interface IOrderDetailService
    {
        Task<List<ResultOrderDetailDto>> GetAllAsync();
        Task<UpdateOrderDetailDto?> GetByIdAsync(int id);
        Task<bool> CreateAsync(CreateOrderDetailDto createOrderDetailDto);
        Task<bool> UpdateAsync(UpdateOrderDetailDto updateOrderDetailDto);
        Task<bool> DeleteAsync(int id);
    }
}
