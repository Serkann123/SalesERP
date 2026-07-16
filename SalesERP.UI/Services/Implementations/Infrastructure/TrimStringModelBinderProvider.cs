using Microsoft.AspNetCore.Mvc.ModelBinding;
using SalesERP.UI.Services.Interfaces.Infrastructure;

namespace SalesERP.UI.Services.Implementations.Infrastructure
{
    public class TrimStringModelBinderProvider : IModelBinderProvider
    {
        public IModelBinder? GetBinder(ModelBinderProviderContext context)
        {
            return context.Metadata.ModelType == typeof(string)
                ? new TrimStringModelBinder() : null;
        }
    }
}