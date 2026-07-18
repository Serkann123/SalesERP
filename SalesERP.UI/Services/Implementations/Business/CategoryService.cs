using SalesERP.UI.Dtos.CategoryDto;
using SalesERP.UI.Services.Implementations.Infrastructure;
using SalesERP.UI.Services.Interfaces.Business;

namespace SalesERP.UI.Services.Implementations.Business
{
    public class CategoryService : BaseCrudService<ResultCategoryDto, CreateCategoryDto,
        UpdateCategoryDto>, ICategoryService
    {

        public string? DeleteErrorMessage { get; private set; }

        public CategoryService(IHttpClientFactory httpClientFactory)
            : base(httpClientFactory, ApiEndpoints.Category)
        {
        }

        public override async Task<bool> DeleteAsync(int id)
        {
            DeleteErrorMessage = null;

            var response =
                await _httpClient.DeleteAsync($"{_controllerName}/{id}");

            if (response.IsSuccessStatusCode)
                return true;

            DeleteErrorMessage =
                await response.Content.ReadAsStringAsync();

            if (string.IsNullOrWhiteSpace(DeleteErrorMessage))
                DeleteErrorMessage = "Kategori silinemedi.";

            return false;
        }
    }
}