using SalesERP.UI.Dtos.CustomerDto;
using SalesERP.UI.Services.Implementations.Infrastructure;
using SalesERP.UI.Services.Interfaces.Business;

namespace SalesERP.UI.Services.Implementations.Business
{
    public class CustomerService : BaseCrudService<ResultCustomerDto, CreateCustomerDto,
        UpdateCustomerDto>, ICustomerService
    {
        public CustomerService(IHttpClientFactory httpClientFactory)
            : base(httpClientFactory, ApiEndpoints.Customer)
        {
        }
    }
}
