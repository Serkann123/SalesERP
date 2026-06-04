using SalesERP.UI.Dtos.CustomerDto;
using SalesERP.UI.Services.Interfaces.Infrastructure;
using SalesERP.UI.ViewModel.Filters;
using X.PagedList;

namespace SalesERP.UI.Services.Interfaces.Business
{
    public interface ICustomerService : IFilteredService<ResultCustomerDto>
    {
        Task<List<ResultCustomerDto>> GetAllAsync();
        Task<IPagedList<ResultCustomerDto>> FieldSalesGetFiltered(FieldSalesCustomerFilterRequestDto req);
        Task<UpdateCustomerDto?> GetByIdAsync(int id);
        Task<(bool ok, HttpResponseMessage? response)> CreateAsync(CreateCustomerDto createCustomerDto);
        Task<(bool ok, HttpResponseMessage? response)> UpdateAsync(UpdateCustomerDto updateCustomerDto);
        Task<bool> DeleteAsync(int id);

    }
}
