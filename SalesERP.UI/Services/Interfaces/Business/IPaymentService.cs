using SalesERP.UI.Dtos.PaymentDto;
using SalesERP.UI.Services.Interfaces.Infrastructure;

namespace SalesERP.UI.Services.Interfaces.Business
{
    public interface IPaymentService : IBaseCrudService<ResultPaymentDto, CreatePaymentDto,
        UpdatePaymentDto>
    {
    }
}
