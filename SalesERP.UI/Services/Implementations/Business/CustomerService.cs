using SalesERP.UI.Dtos.CustomerDto;
using SalesERP.UI.Services.Implementations.Infrastructure;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.ViewModel.Filters;
using X.PagedList;

namespace SalesERP.UI.Services.Implementations.Business
{
    public class CustomerService : BaseCrudService<ResultCustomerDto, CreateCustomerDto,
        UpdateCustomerDto>, ICustomerService
    {
        public CustomerService(IHttpClientFactory httpClientFactory)
            : base(httpClientFactory, "Customer")
        {
        }

        public async Task<IPagedList<ResultCustomerDto>> FieldSalesGetFiltered(FieldSalesCustomerFilterRequestDto req)
        {
            return await GetFieldSalesPagedListAsync<ResultCustomerDto, FieldSalesCustomerFilterRequestDto>
            (
                "Customer/FieldSalesGetFiltered", req,
                url =>
                {
                    if (!string.IsNullOrWhiteSpace(req.City))
                        url += $"&City={req.City}";

                    if (!string.IsNullOrWhiteSpace(req.District))
                        url += $"&District={req.District}";

                    return url;
                }
            );
        }
    }
}
