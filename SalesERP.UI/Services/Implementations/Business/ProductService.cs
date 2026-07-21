using SalesERP.UI.Dtos.ProductDto;
using SalesERP.UI.Services.Implementations.Infrastructure;
using SalesERP.UI.Services.Interfaces.Business;

namespace SalesERP.UI.Services.Implementations.Business
{
    public class ProductService : BaseCrudService<ResultProductDto, CreateProductDto,
        UpdateProductDto>, IProductService
    {
        public ProductService(IHttpClientFactory httpClientFactory)
            : base(httpClientFactory, ApiEndpoints.Product)
        {
        }

        public async Task<ProductDetailDto?> GetDetailAsync(int id)
        {
            if (id <= 0)
                return null;

            var response = await _httpClient.GetAsync($"{_controllerName}/{id}");
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return null;

            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ProductDetailDto>();
        }
    }
}
