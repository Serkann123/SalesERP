using SalesERP.UI.Dtos.CategoryDto;
using SalesERP.UI.Services.Interfaces.Infrastructure;

namespace SalesERP.UI.Services.Interfaces.Business
{
    public interface ICategoryService : IBaseCrudService<ResultCategoryDto, CreateCategoryDto,
        UpdateCategoryDto>
    {
        string? DeleteErrorMessage { get; }
    }
}
