using SalesERP.UI.ViewModel.Comon;
using X.PagedList;

namespace SalesERP.UI.Services.Interfaces.Infrastructure
{
    public interface IFilteredService<TDto> where TDto : class
    {
        Task<IPagedList<TDto>> GetFilteredAsync(BaseFilterRequest req);
    }
}
