using SalesERP.UI.Dtos.ProductDto;
using SalesERP.UI.Services.Implementations.Infrastructure;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.ViewModel.Filters;
using X.PagedList;

namespace SalesERP.UI.Services.Implementations.Business
{
    public class ProductService : BaseCrudService<ResultProductDto, CreateProductDto,
        UpdateProductDto>, IProductService
    {
        public ProductService(IHttpClientFactory httpClientFactory)
            : base(httpClientFactory, "Product")
        {
        }

        public async Task<List<ResultProductDto>> ResultProductsWithCategoryAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<ResultProductDto>>("Product/WithCategory");
        }

        public async Task<IPagedList<ResultProductDto>> FieldSalesCatalogGetFiltered(FieldSalesCatalogFilterRequestDto req)
        {
            return await GetFieldSalesPagedListAsync<ResultProductDto, FieldSalesCatalogFilterRequestDto>
            (
                "Product/FieldSalesCatalogGetFiltered", req,
                url =>
                {
                    if (req.CategoryId.HasValue)
                        url += $"&CategoryId={req.CategoryId}";

                    return url;
                }
            );
        }
    }
}
