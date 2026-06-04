using SalesERP.UI.Dtos.OrderDetailDto;
using SalesERP.UI.Services.Interfaces.Infrastructure;

namespace SalesERP.UI.Services.Interfaces.Business
{
    public interface IOrderDetailService : IFilteredService<ResultOrderDetailDto>
    {
        Task<List<ResultOrderDetailDto>> GetAllAsync();
        Task<UpdateOrderDetailDto?> GetByIdAsync(int id);
        Task<(bool ok, HttpResponseMessage? response)> CreateAsync(CreateOrderDetailDto createOrderDetailDto);
        Task<(bool ok, HttpResponseMessage? response)> UpdateAsync(UpdateOrderDetailDto updateOrderDetailDto);
        Task<bool> DeleteAsync(int id);
    }
}
