using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.ViewModel.Comon;
using SalesERP.UI.ViewModel.Filters;
using X.PagedList;

namespace SalesERP.UI.Areas.FieldSales.Controllers
{
    public class FieldSalesBaseController : Controller
    {
        protected bool IsAjaxRequest()
            => Request.Headers["X-Requested-With"] == "XMLHttpRequest";

        protected IActionResult ViewOrPartial<TModel>(string partialViewName, TModel model)
        {
            if (IsAjaxRequest())
                return PartialView(partialViewName, model);

            return View(model);
        }

        protected async Task<IActionResult> HandleAutocompleteAsync<TFilter, TSource, TTargetData>(
            string query,
            Func<TFilter, Task<IPagedList<TSource>>> getFilteredDataFunc,
            Func<TSource, TTargetData> mapDataFunc,
            Func<TSource, string> mapValueFunc

            ) where TTargetData : class where TFilter : BaseFilterRequest, new()
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return Json(new AutocompleteResponseViewModel<TTargetData>());
            }

            var req = new TFilter
            {
                Search = query,
                SearchFields = new List<string> { "Name" }
            };

            var sourceList = await getFilteredDataFunc(req);

            var response = new AutocompleteResponseViewModel<TTargetData>
            {
                Suggestions = sourceList.Select(item => new AutocompleteSuggestionViewModel<TTargetData>
                {
                    Value = mapValueFunc(item),
                    Data = mapDataFunc(item)
                }).ToList()
            };

            return Json(response);
        }
    }
}
