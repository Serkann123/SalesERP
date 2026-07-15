using SalesERP.UI.Dtos.ProductDto;
using SalesERP.UI.Services.Implementations.Infrastructure;
using SalesERP.UI.Services.Interfaces.Business;

namespace SalesERP.UI.Services.Implementations.Business
{
    public class ProductService : BaseCrudService<ResultProductDto, CreateProductDto,
        UpdateProductDto>, IProductService
    {
        public ProductService(IHttpClientFactory httpClientFactory)
            : base(httpClientFactory, "Product")
        {
        }
    }
}
