using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using SalesERP.UI.Services.Interfaces.Infrastructure;

namespace SalesERP.UI.WebHelpers
{
    [HtmlTargetElement("secure-a", Attributes = "asp-hashed-id")]
    public class SecureAnchorTagHelper : AnchorTagHelper
    {
        private readonly IHashProvider _hashProvider;

        [HtmlAttributeName("asp-hashed-id")]
        public int HashedId { get; set; }

        public SecureAnchorTagHelper(IHtmlGenerator generator, IHashProvider hashProvider)
            : base(generator)
        {
            _hashProvider = hashProvider;
        }

        // Normal A etiketinin bütün özelliklerini alıp ekstra olarak ID hashleme ekleyerek
        // Custom bir Tag Helper oluşturduk silme işlemi için.

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "a"; // Tag ismi "a" olarak kalır

            HashidsRouteHelper.SetHashedRouteId(RouteValues, _hashProvider, HashedId);

            output.Attributes.RemoveAll("asp-hashed-id");

            // Ana sınıfın form action URL'ini üretmesi için base metodu çağırıyoruz
            base.Process(context, output);
        }
    }
}
