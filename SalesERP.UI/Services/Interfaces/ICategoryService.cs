using SalesERP.UI.Dtos.CategoryDto;

namespace SalesERP.UI.Services.Interfaces
{
    public interface ICategoryService : IFilteredService<ResultCategoryDto>
    {
        Task<List<ResultCategoryDto>> GetAllAsync();
        Task<UpdateCategoryDto?> GetByIdAsync(int id);
        Task<(bool ok, HttpResponseMessage? response)> CreateAsync(CreateCategoryDto createCategoryDto);
        Task<(bool ok, HttpResponseMessage? response)> UpdateAsync(UpdateCategoryDto updateCategoryDto);
        Task<bool> DeleteAsync(int id);
    }
}
