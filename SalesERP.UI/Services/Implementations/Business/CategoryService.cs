using SalesERP.UI.Dtos.CategoryDto;
using SalesERP.UI.Services.Implementations.Infrastructure;
using SalesERP.UI.Services.Interfaces.Business;

namespace SalesERP.UI.Services.Implementations.Business
{
    public class CategoryService : BaseCrudService<ResultCategoryDto, CreateCategoryDto,
        UpdateCategoryDto>, ICategoryService
    {
        public CategoryService(IHttpClientFactory httpClientFactory)
            : base(httpClientFactory, ApiEndpoints.Category)
        {
        }
    }
}
