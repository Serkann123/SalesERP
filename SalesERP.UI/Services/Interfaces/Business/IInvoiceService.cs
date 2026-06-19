using SalesERP.UI.Dtos.InvoiceDto;
using SalesERP.UI.Services.Interfaces.Infrastructure;

namespace SalesERP.UI.Services.Interfaces.Business
{
    public interface IInvoiceService : IBaseCrudService<ResultInvoiceDto, CreateInvoiceDto,
        UpdateInvoiceDto>
    {
    }
}
