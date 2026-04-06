using SalesERP.UI.Dtos.ProductDto;

namespace SalesERP.UI.Services.Interfaces
{
    public interface IProductService
    {
        Task<List<ResultProductDto>> GetAllAsync();
        Task<UpdateProductDto?> GetByIdAsync(int id);
        Task<bool> CreateAsync(CreateProductDto createProductDto);
        Task<bool> UpdateAsync(UpdateProductDto updateProductDto);
        Task<bool> DeleteAsync(int id);
    }
}
