using SalesERP.UI.Dtos.CategoryDto;
using SalesERP.UI.ViewModel;
using X.PagedList;

namespace SalesERP.UI.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<List<ResultCategoryDto>> GetAllAsync();
        Task<UpdateCategoryDto?> GetByIdAsync(int id);
        Task<bool> CreateAsync(CreateCategoryDto createCategoryDto);
        Task<bool> UpdateAsync(UpdateCategoryDto updateCategoryDto);
        Task<bool> DeleteAsync(int id);
        Task<IPagedList<ResultCategoryDto>> GetFilteredAsync(BaseFilterRequest req);
    }
}
