using SalesERP.UI.ViewModel;
using X.PagedList;

namespace SalesERP.UI.Services.Interfaces
{
    public interface IFilteredService<TDto> 
    {
        Task<IPagedList<TDto>> GetFilteredAsync(BaseFilterRequest req);
    }
}
