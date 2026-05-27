using Microsoft.AspNetCore.Mvc.ModelBinding;
using SalesERP.UI.Services.Interfaces.Infrastructure;

namespace SalesERP.UI.Services.Implementations.Infrastructure
{
    public class HashidsModelBinder : IModelBinder
    {
        private readonly IHashProvider _hashProvider;

        public HashidsModelBinder(IHashProvider hashProvider)
        {
            _hashProvider = hashProvider;
        }

        public Task BindModelAsync(ModelBindingContext bindingContext)
        {
            var valueProviderResult = bindingContext.ValueProvider.GetValue(bindingContext.ModelName);

            if (valueProviderResult == ValueProviderResult.None)
            {
                return Task.CompletedTask;
            }

            bindingContext.ModelState.SetModelValue(bindingContext.ModelName, valueProviderResult);

            string value = valueProviderResult.FirstValue;

            if (string.IsNullOrEmpty(value))
            {
                return Task.CompletedTask;
            }

            int decodedId = _hashProvider.Decode(value);

            if (decodedId > 0)
            {
                bindingContext.Result = ModelBindingResult.Success(decodedId);
            }
            else
            {
                bindingContext.ModelState.TryAddModelError(bindingContext.ModelName, "Geçersiz ID formatı.");
            }

            return Task.CompletedTask;
        }
    }
}
