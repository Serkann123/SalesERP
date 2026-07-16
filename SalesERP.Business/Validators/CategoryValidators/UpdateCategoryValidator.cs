using FluentValidation;
using SalesERP.Business.Abstract;
using SalesERP.DTO.CategoryDto;
using SalesERP.Shared.Validators.Category;


namespace SalesERP.Business.Validators.CategoryValidators
{
    public class UpdateCategoryValidator : CategoryValidatorBase<UpdateCategoryDto>
    {
        public UpdateCategoryValidator(ICategoryDal categoryDal)
        {
            AddIdRule(x => x.CategoryId);

            AddCommonRules(x => x.Name, x => x.Description);

            // Api'ye özel kurallar

            RuleFor(x => x.Status)
                .NotNull().WithMessage("Durum bilgisi belirtilmelidir.");
        }
    }
}
