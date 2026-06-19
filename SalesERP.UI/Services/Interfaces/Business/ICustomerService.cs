using SalesERP.UI.Dtos.CustomerDto;
using SalesERP.UI.Services.Interfaces.Infrastructure;
using SalesERP.UI.ViewModel.Filters;
using X.PagedList;

namespace SalesERP.UI.Services.Interfaces.Business
{
    public interface ICustomerService : IBaseCrudService<ResultCustomerDto, CreateCustomerDto,
        UpdateCustomerDto>
    {
        Task<IPagedList<ResultCustomerDto>> FieldSalesGetFiltered(FieldSalesCustomerFilterRequestDto req);
    }
}
