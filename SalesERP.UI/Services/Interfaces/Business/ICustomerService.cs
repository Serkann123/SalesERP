using SalesERP.UI.Dtos.CustomerDto;
using SalesERP.UI.Services.Interfaces.Infrastructure;

namespace SalesERP.UI.Services.Interfaces.Business
{
    public interface ICustomerService : IBaseCrudService<ResultCustomerDto, CreateCustomerDto,
        UpdateCustomerDto>
    {
    }
}
