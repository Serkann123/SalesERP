using Microsoft.AspNetCore.Mvc;
using SalesERP.UI.Services.Implementations.Infrastructure;

namespace SalesERP.UI.WebHelpers
{
    [AttributeUsage(AttributeTargets.Parameter | AttributeTargets.Property)]
    public class FromHashidsAttribute : ModelBinderAttribute
    {
        public FromHashidsAttribute() : base(typeof(HashidsModelBinder))
        {
        }

    }
}
