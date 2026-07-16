using SalesERP.Business.Abstract;
using SalesERP.DTO.CategoryDto;
using SalesERP.Shared.Validators.Category;

namespace SalesERP.Business.Validators.CategoryValidators
{
    public class CreateCategoryValidator : CategoryValidatorBase<CreateCategoryDto>
    {
        public CreateCategoryValidator(ICategoryDal categoryDal)
        {
            AddCommonRules(x => x.Name, x => x.Description);
        }
    }
}
