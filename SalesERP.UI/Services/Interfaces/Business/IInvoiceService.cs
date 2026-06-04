using SalesERP.UI.Dtos.InvoiceDto;
using SalesERP.UI.Services.Interfaces.Infrastructure;

namespace SalesERP.UI.Services.Interfaces.Business
{
    public interface IInvoiceService : IFilteredService<ResultInvoiceDto>
    {
        Task<List<ResultInvoiceDto>> GetAllAsync();
        Task<UpdateInvoiceDto?> GetByIdAsync(int id);
        Task<(bool ok, HttpResponseMessage? response)> CreateAsync(CreateInvoiceDto createInvoiceDto);
        Task<(bool ok, HttpResponseMessage? response)> UpdateAsync(UpdateInvoiceDto updateInvoiceDto);
        Task<bool> DeleteAsync(int id);
    }
}
