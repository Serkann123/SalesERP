using SalesERP.Shared.Validators.Category;
using SalesERP.UI.Dtos.CategoryDto;


namespace SalesERP.UI.Validators.CategoryValidator
{
    public class CreateCategoryValidator : CategoryValidatorBase<CreateCategoryDto>
    {
        public CreateCategoryValidator()
        {
            AddCommonRules(x => x.Name, x => x.Description);
        }
    }
}