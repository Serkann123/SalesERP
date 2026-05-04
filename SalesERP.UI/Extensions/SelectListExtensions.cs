using Microsoft.AspNetCore.Mvc.Rendering;

namespace SalesERP.UI.Extensions
{
    public static class SelectListExtensions
    {
        public static List<SelectListItem> ToSelectList<T>(this IEnumerable<T> list, Func<T,object> valueSelector, Func<T,string> textSelector)
        {
            return list.Select(x => new SelectListItem
            {
                Value = valueSelector(x)?.ToString(),
                Text = textSelector(x)
            }).ToList();
        }
    }
}
