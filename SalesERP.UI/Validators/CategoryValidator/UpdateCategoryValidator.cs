
using SalesERP.Shared.Validators.Category;
using SalesERP.UI.Dtos.CategoryDto;

namespace SalesERP.UI.Validators.CategoryValidator
{
    public class UpdateCategoryValidator : CustomerValidatorBase<UpdateCategoryDto>
    {
        public UpdateCategoryValidator()
        {
            AddIdRule(x => x.CategoryId);

            AddCommonRules(x => x.Name, x => x.Description);

            // UI'a özel kurallar
        }
    }
}
