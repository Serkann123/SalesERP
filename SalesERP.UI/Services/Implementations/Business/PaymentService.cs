using SalesERP.UI.Dtos.PaymentDto;
using SalesERP.UI.Services.Implementations.Infrastructure;
using SalesERP.UI.Services.Interfaces.Business;

namespace SalesERP.UI.Services.Implementations.Business
{
    public class PaymentService : BaseCrudService<ResultPaymentDto, CreatePaymentDto,
        UpdatePaymentDto>, IPaymentService
    {
        public PaymentService(IHttpClientFactory httpClientFactory)
            : base(httpClientFactory, ApiEndpoints.Payment)
        {
        }
    }
}
