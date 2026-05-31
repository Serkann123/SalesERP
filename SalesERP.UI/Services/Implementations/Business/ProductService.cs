using SalesERP.UI.Dtos.ProductDto;
using SalesERP.UI.Services.Implementations.Infrastructure;
using SalesERP.UI.Services.Interfaces.Business;
using SalesERP.UI.ViewModel.Comon;
using SalesERP.UI.ViewModel.Filters;
using X.PagedList;

namespace SalesERP.UI.Services.Implementations.Business
{
    public class ProductService : BaseService, IProductService
    {
        public ProductService(IHttpClientFactory httpClientFactory) : base(httpClientFactory)
        {
        }

        public async Task<(bool ok, HttpResponseMessage? response)> CreateAsync(CreateProductDto createProductDto)
        {
            var response = await _httpClient.PostAsJsonAsync("Product", createProductDto);
            if (response.IsSuccessStatusCode)
                return (true, null);

            return (false, response);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"Product/{id}");
            return response.IsSuccessStatusCode;
        }

        public async Task<List<ResultProductDto>> GetAllAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<ResultProductDto>>("Product")
                ?? new List<ResultProductDto>();
        }

        public async Task<List<ResultProductsWithCategory>> ResultProductsWithCategoryAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<ResultProductsWithCategory>>("Product/WithCategory");
        }

        public async Task<UpdateProductDto?> GetByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<UpdateProductDto>($"Product/{id}");
        }

        public async Task<IPagedList<ResultProductsWithCategory>> GetFilteredAsync(BaseFilterRequest req)
        {
            return await GetPagedListAsync<ResultProductsWithCategory>("Product/Filter", req);
        }

        public async Task<(bool ok, HttpResponseMessage? response)> UpdateAsync(UpdateProductDto updateProductDto)
        {
            var response = await _httpClient.PutAsJsonAsync("Product", updateProductDto);
            if (response.IsSuccessStatusCode)
                return (true, null);

            return (false, response);
        }


        public async Task<IPagedList<ResultProductsWithCategory>> FieldSalesCatalogGetFiltered(FieldSalesCatalogFilterRequestDto req)
        {
            return await GetFieldSalesPagedListAsync<ResultProductsWithCategory, FieldSalesCatalogFilterRequestDto>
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
