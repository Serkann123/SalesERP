using FluentValidation;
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

            RuleFor(x => x.Name)
                .MustAsync(async (name, cancellationToken) =>
                {
                    if (string.IsNullOrWhiteSpace(name))
                    {
                        return true;
                    }

                    var exists = await categoryDal.ExistsByNameAsync(name);

                    return !exists;
                })
                .WithMessage("Bu kategori adı zaten kullanılıyor.");
        }
    }
}
