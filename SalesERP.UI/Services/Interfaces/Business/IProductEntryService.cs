using SalesERP.UI.Dtos.ProductEntryDto;
using SalesERP.UI.Services.Interfaces.Infrastructure;

namespace SalesERP.UI.Services.Interfaces.Business
{
    public interface IProductEntryService : IFilteredService<ResultProductEntryDto>
    {
        Task<List<ResultProductEntryDto>> GetAllAsync();
        Task<UpdateProductEntryDto?> GetByIdAsync(int id);
        Task<(bool ok, HttpResponseMessage? response)> CreateAsync(CreateProductEntryDto createProductEntryDto);
        Task<(bool ok, HttpResponseMessage? response)> UpdateAsync(UpdateProductEntryDto updateProductEntryDto);
        Task<bool> DeleteAsync(int id);
    }
}
