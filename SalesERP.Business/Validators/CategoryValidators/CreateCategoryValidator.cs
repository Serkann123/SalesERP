using FluentValidation;
using SalesERP.DTO.CategoryDto;
using SalesERP.Shared.Validators.Category;

namespace SalesERP.Business.Validators.CategoryValidators
{
    public class CreateCategoryValidator : CustomerValidatorBase<CreateCategoryDto>
    {
        public CreateCategoryValidator()
        {
            AddCommonRules(x => x.Name, x => x.Description);

            // Api'ye özel kurallar

            RuleFor(x => x.Status)
                .NotNull().WithMessage("Durum bilgisi belirtilmelidir.");
        }
    }
}
