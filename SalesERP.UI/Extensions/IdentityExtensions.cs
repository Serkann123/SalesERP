using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace SalesERP.UI.Extensions
{
    public static class IdentityExtensions
    {
        public static void AddToModelState<T>(this IdentityResult result, ModelStateDictionary modelState)
        {
            var properties = typeof(T).GetProperties().Select(p => p.Name).ToList();

            foreach (var error in result.Errors)
            {
                var key = properties.FirstOrDefault(p => error.Code.Contains(p)) ?? string.Empty;
                modelState.AddModelError(key, error.Description);
            }
        }
    }
}
