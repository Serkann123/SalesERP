using FluentValidation;
using SalesERP.UI.Dtos.CategoryDto;

namespace SalesERP.UI.Validators.CategoryValidator
{
    public class CreateCategoryValidator : AbstractValidator<CreateCategoryDto>
    {
        public CreateCategoryValidator()
        {
            RuleFor(x => x.Name)
               .NotEmpty().WithMessage("Kategori adı boş geçilemez.")
               .MinimumLength(2).WithMessage("Kategori adı en az 2 karakter olmalıdır.")
               .MaximumLength(50).WithMessage("Kategori adı en fazla 50 karakter olabilir.");

            RuleFor(x => x.Description)
                     .NotEmpty().WithMessage("Açıklama boş geçilemez.")
                    .MaximumLength(200).WithMessage("Açıklama 200 karakterden fazla olamaz.");

        }
    }
}
