using SalesERP.UI.Dtos.CategoryDto;

namespace SalesERP.UI.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<List<ResultCategoryDto>> GetAllAsync();
        Task<UpdateCategoryDto?> GetByIdAsync(int id);
        Task<bool> CreateAsync(CreateCategoryDto createCategoryDto);
        Task<bool> UpdateAsync(UpdateCategoryDto updateCategoryDto);
        Task<bool> DeleteAsync(int id);
    }
}
