using SalesERP.UI.Dtos.ProductEntryDto;

namespace SalesERP.UI.Services.Interfaces.Business
{
    public interface IProductEntryService
    {
        Task<List<ResultProductEntryDto>> GetAllAsync();
        Task<UpdateProductEntryDto?> GetByIdAsync(int id);
        Task<bool> CreateAsync(CreateProductEntryDto createProductEntryDto);
        Task<bool> UpdateAsync(UpdateProductEntryDto updateProductEntryDto);
        Task<bool> DeleteAsync(int id);
    }
}
