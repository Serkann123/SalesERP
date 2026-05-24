using SalesERP.UI.Dtos.PaymentDto;

namespace SalesERP.UI.Services.Interfaces.Business
{
    public interface IPaymentService
    {
        Task<List<ResultPaymentDto>> GetAllAsync();
        Task<UpdatePaymentDto?> GetByIdAsync(int id);
        Task<bool> CreateAsync(CreatePaymentDto createPaymentDto);
        Task<bool> UpdateAsync(UpdatePaymentDto updatePaymentDto);
        Task<bool> DeleteAsync(int id);
    }
}
