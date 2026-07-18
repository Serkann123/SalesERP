using SalesERP.UI.Dtos.InvoiceDto;
using SalesERP.UI.Services.Implementations.Infrastructure;
using SalesERP.UI.Services.Interfaces.Business;

namespace SalesERP.UI.Services.Implementations.Business
{
    public class InvoiceService : BaseCrudService<ResultInvoiceDto, CreateInvoiceDto,
        UpdateInvoiceDto>, IInvoiceService
    {
        public InvoiceService(IHttpClientFactory httpClientFactory)
           : base(httpClientFactory, ApiEndpoints.Invoice)
        {
        }
    }
}
