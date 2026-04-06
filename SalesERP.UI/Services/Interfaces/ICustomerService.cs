using SalesERP.UI.Dtos.CustomerDto;

namespace SalesERP.UI.Services.Interfaces
{
    public interface ICustomerService
    {
        Task<List<ResultCustomerDto>> GetAllAsync();
        Task<UpdateCustomerDto?> GetByIdAsync(int id);
        Task<bool> CreateAsync(CreateCustomerDto createCustomerDto);
        Task<bool> UpdateAsync(UpdateCustomerDto updateCustomerDto);
        Task<bool> DeleteAsync(int id);
    }
}
