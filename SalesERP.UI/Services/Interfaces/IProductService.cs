using SalesERP.UI.Dtos.ProductDto;

namespace SalesERP.UI.Services.Interfaces
{
    public interface IProductService : IFilteredService<ResultProductsWithCategory>
    {
        Task<List<ResultProductDto>> GetAllAsync();
        Task<List<ResultProductsWithCategory>> ResultProductsWithCategoryAsync();
        Task<UpdateProductDto?> GetByIdAsync(int id);
        Task<(bool ok, HttpResponseMessage? response)> CreateAsync(CreateProductDto createCategoryDto);
        Task<(bool ok, HttpResponseMessage? response)> UpdateAsync(UpdateProductDto createCategoryDto);
        Task<bool> DeleteAsync(int id);
    }
}
