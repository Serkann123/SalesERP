using Microsoft.AspNetCore.Mvc.Rendering;

namespace SalesERP.UI.Extensions
{
    public static class SelectListExtensions
    {
        public static List<SelectListItem> ToSelectList<T>(this IEnumerable<T> list, Func<T,string> valueSelector, Func<T,string> TextSelector, string? selectedValue=null)
        {
            return list.Select(x => new SelectListItem
            {
                Value = valueSelector(x),
                Text = TextSelector(x),
                Selected = valueSelector(x) == selectedValue
            }).ToList();
        }
    }
}
