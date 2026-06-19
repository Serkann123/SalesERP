using SalesERP.Shared.Validators.Category;
using SalesERP.UI.Dtos.CategoryDto;


namespace SalesERP.UI.Validators.CategoryValidator
{
    public class CreateCategoryValidator : CustomerValidatorBase<CreateCategoryDto>
    {
        public CreateCategoryValidator()
        {
            AddCommonRules(x => x.Name, x => x.Description);

            // UI'a özel kurallar
        }
    }
}