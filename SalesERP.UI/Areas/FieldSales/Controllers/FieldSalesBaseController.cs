using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.ViewModels.Common;
using SalesERP.UI.ViewModels.Filters;
using X.PagedList;

namespace SalesERP.UI.Areas.FieldSales.Controllers
{
    public class FieldSalesBaseController : Controller
    {
        protected bool IsAjaxRequest()
            => Request.Headers["X-Requested-With"] == "XMLHttpRequest";

        protected IActionResult ViewOrPartial<TModel>(
            string partialViewName,
            TModel model)
        {
            if (IsAjaxRequest())
                return PartialView(partialViewName, model);

            return View(model);
        }

        protected async Task<IActionResult>
            HandleAutocompleteAsync<TSource, TTargetData>(
                string query,
                Func<GridifyRequest, Task<IPagedList<TSource>>> getDataFunc,
                Func<TSource, TTargetData> mapDataFunc,
                Func<TSource, string> mapValueFunc,
                string searchField = "Name")
            where TTargetData : class
        {
            if (string.IsNullOrWhiteSpace(query))
                return Json(new AutocompleteResponseViewModel<TTargetData>());

            var search = Escape(query.Trim());

            var request = new GridifyRequest
            {
                Page = 1,
                PageSize = 10,
                Filter = $"{searchField}=*{search}",
                OrderBy = searchField
            };

            var sourceList = await getDataFunc(request);

            var response = new AutocompleteResponseViewModel<TTargetData>
            {
                Suggestions = sourceList.Select(item =>
                    new AutocompleteSuggestionViewModel<TTargetData>
                    {
                        Value = mapValueFunc(item),
                        Data = mapDataFunc(item)
                    }).ToList()
            };

            return Json(response);
        }

        private static string Escape(string value)
        {
            return value
                .Replace("\\", "\\\\")
                .Replace(",", "\\,")
                .Replace("|", "\\|")
                .Replace("(", "\\(")
                .Replace(")", "\\)");
        }
    }
}