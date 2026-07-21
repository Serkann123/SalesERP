using SalesERP.UI.ViewModels.Common;
using X.PagedList;

namespace SalesERP.UI.Services.Interfaces.Infrastructure
{
    public interface IBaseCrudService<TResultDto, TCreateDto, TUpdateDto>
        where TResultDto : class
    {
        string? LastErrorMessage { get; }
        Task<IPagedList<TResultDto>> GetAllAsync(GridifyRequest request);
        Task<List<TResultDto>> GetAllAsync();
        Task<TUpdateDto?> GetByIdAsync(int id);
        Task<(bool ok, HttpResponseMessage? response)> CreateAsync(TCreateDto createDto);
        Task<(bool ok, HttpResponseMessage? response)> UpdateAsync(TUpdateDto updateDto);
        Task<bool> DeleteAsync(int id);
    }
}
