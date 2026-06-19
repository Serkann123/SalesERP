using FluentValidation;
using SalesERP.DTO.CategoryDto;
using SalesERP.Shared.Validators.Category;


namespace SalesERP.Business.Validators.CategoryValidators
{
    public class UpdateCategoryValidator : CustomerValidatorBase<UpdateCategoryDto>
    {
        public UpdateCategoryValidator()
        {
            AddIdRule(x => x.CategoryId);

            AddCommonRules(x => x.Name, x => x.Description);

            // Api'ye özel kurallar

            RuleFor(x => x.Status)
                .NotNull().WithMessage("Durum bilgisi belirtilmelidir.");
        }
    }
}
