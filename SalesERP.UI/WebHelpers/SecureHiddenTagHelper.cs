using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using SalesERP.UI.Services.Interfaces.Infrastructure;

namespace SalesERP.UI.WebHelpers
{
    [HtmlTargetElement("secure-hidden", Attributes = "asp-for,asp-hashed-id")]
    public class SecureHiddenTagHelper : TagHelper
    {
        private readonly IHashProvider _hashProvider;

        public SecureHiddenTagHelper(IHashProvider hashProvider)
        {
            _hashProvider = hashProvider;
        }

        [HtmlAttributeName("asp-for")]
        public ModelExpression AspFor { get; set; }

        [HtmlAttributeName("asp-hashed-id")]
        public int HashedId { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "input";

            output.TagMode = TagMode.SelfClosing;

            output.Attributes.SetAttribute("type", "hidden");

            output.Attributes.SetAttribute("id", AspFor.Name);

            output.Attributes.SetAttribute("name", AspFor.Name);

            output.Attributes.SetAttribute("value",
                _hashProvider.Encode(HashedId));

            output.Attributes.RemoveAll("asp-for");

            output.Attributes.RemoveAll("asp-hashed-id");
        }
    }
}