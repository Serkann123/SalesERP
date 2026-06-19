using SalesERP.UI.Dtos.ProductDto;
using SalesERP.UI.Services.Interfaces.Infrastructure;
using SalesERP.UI.ViewModel.Filters;
using X.PagedList;

namespace SalesERP.UI.Services.Interfaces.Business
{
    public interface IProductService : IBaseCrudService<ResultProductDto, CreateProductDto,
        UpdateProductDto>
    {
        Task<IPagedList<ResultProductDto>> FieldSalesCatalogGetFiltered(FieldSalesCatalogFilterRequestDto req);
        Task<List<ResultProductDto>> ResultProductsWithCategoryAsync();
    }
}
