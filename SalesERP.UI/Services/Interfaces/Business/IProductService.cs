using SalesERP.UI.Dtos.ProductDto;
using SalesERP.UI.Services.Interfaces.Infrastructure;
using SalesERP.UI.ViewModel.Filters;
using X.PagedList;

namespace SalesERP.UI.Services.Interfaces.Business
{
    public interface IProductService : IFilteredService<ResultProductsWithCategory>
    {
        Task<List<ResultProductDto>> GetAllAsync();
        Task<IPagedList<ResultProductsWithCategory>> FieldSalesCatalogGetFiltered(FieldSalesCatalogFilterRequestDto req);
        Task<List<ResultProductsWithCategory>> ResultProductsWithCategoryAsync();
        Task<UpdateProductDto?> GetByIdAsync(int id);
        Task<(bool ok, HttpResponseMessage? response)> CreateAsync(CreateProductDto createCategoryDto);
        Task<(bool ok, HttpResponseMessage? response)> UpdateAsync(UpdateProductDto createCategoryDto);
        Task<bool> DeleteAsync(int id);
    }
}
