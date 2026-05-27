using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using SalesERP.UI.Services.Interfaces.Infrastructure;

namespace SalesERP.UI.WebHelpers
{
    [HtmlTargetElement("secure-form", Attributes = "asp-hashed-id")]
    public class SecureFormTagHelper : FormTagHelper
    {
        private readonly IHashProvider _hashProvider;

        [HtmlAttributeName("asp-hashed-id")]
        public int HashedId { get; set; }

        public SecureFormTagHelper(IHtmlGenerator generator, IHashProvider hashProvider)
            : base(generator)
        {
            _hashProvider = hashProvider;
        }

        // Normal Form etiketinin bütün özelliklerini alıp ekstra olarak ID hashleme ekleyerek
        // Custom bir Tag Helper oluşturduk Güncelleme işlemi için.

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "form";

            HashidsRouteHelper.SetHashedRouteId(RouteValues, _hashProvider, HashedId);

            output.Attributes.RemoveAll("asp-hashed-id");

            // Ana sınıfın form action URL'ini üretmesi için base metodu çağırıyoruz
            base.Process(context, output);
        }
    }
}