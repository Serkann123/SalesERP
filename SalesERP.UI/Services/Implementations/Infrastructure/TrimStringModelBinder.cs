using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace SalesERP.UI.Services.Implementations.Infrastructure
{
    public class TrimStringModelBinder : IModelBinder
    {
        public Task BindModelAsync(ModelBindingContext context)
        {
            var valueResult = context.ValueProvider.GetValue(context.ModelName);

            if (valueResult == ValueProviderResult.None)
                return Task.CompletedTask;

            context.ModelState.SetModelValue(context.ModelName, valueResult);

            var value = valueResult.FirstValue;
            var normalized = string.IsNullOrWhiteSpace(value) ? null : value.Trim();

            context.Result = ModelBindingResult.Success(normalized);
            return Task.CompletedTask;
        }
    }
}