using SalesERP.UI.Dtos.PaymentDto;
using SalesERP.UI.Services.Interfaces.Infrastructure;

namespace SalesERP.UI.Services.Interfaces.Business
{
    public interface IPaymentService : IFilteredService<ResultPaymentDto>
    {
        Task<List<ResultPaymentDto>> GetAllAsync();
        Task<UpdatePaymentDto?> GetByIdAsync(int id);
        Task<(bool ok, HttpResponseMessage? response)> CreateAsync(CreatePaymentDto createPaymentDto);
        Task<(bool ok, HttpResponseMessage? response)> UpdateAsync(UpdatePaymentDto updatePaymentDto);
        Task<bool> DeleteAsync(int id);
    }
}
