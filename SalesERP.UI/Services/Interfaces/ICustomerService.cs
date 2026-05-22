using SalesERP.UI.Dtos.CustomerDto;
using SalesERP.UI.ViewModel;
using X.PagedList;

namespace SalesERP.UI.Services.Interfaces
{
    public interface ICustomerService
    {
        Task<List<ResultCustomerDto>> GetAllAsync();
        Task<IPagedList<ResultCustomerDto>> GetFilteredAsync(FieldSalesFilterRequestDto req);
        Task<UpdateCustomerDto?> GetByIdAsync(int id);
        Task<bool> CreateAsync(CreateCustomerDto createCustomerDto);
        Task<bool> UpdateAsync(UpdateCustomerDto updateCustomerDto);
        Task<bool> DeleteAsync(int id);

    }
}
