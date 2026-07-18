using SalesERP.UI.Dtos.ProductEntryDto;
using SalesERP.UI.Services.Implementations.Infrastructure;
using SalesERP.UI.Services.Interfaces.Business;

namespace SalesERP.UI.Services.Implementations.Business
{
    public class ProductEntryService : BaseCrudService<ResultProductEntryDto, CreateProductEntryDto,
        UpdateProductEntryDto>, IProductEntryService
    {
        public ProductEntryService(IHttpClientFactory httpClientFactory)
            : base(httpClientFactory, ApiEndpoints.ProductEntry)
        {
        }
    }
}
