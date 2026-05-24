using SalesERP.UI.Dtos.InvoiceDto;

namespace SalesERP.UI.Services.Interfaces.Business
{
    public interface IInvoiceService
    {
        Task<List<ResultInvoiceDto>> GetAllAsync();
        Task<UpdateInvoiceDto?> GetByIdAsync(int id);
        Task<bool> CreateAsync(CreateInvoiceDto createInvoiceDto);
        Task<bool> UpdateAsync(UpdateInvoiceDto updateInvoiceDto);
        Task<bool> DeleteAsync(int id);
    }
}
