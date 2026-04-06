
using FluentValidation;
using SalesERP.DTO.CategoryDto;

namespace SalesERP.Business.Validators.CategoryValidators
{
    public class UpdateCategoryValidator:AbstractValidator<UpdateCategoryDto>
    {
        public UpdateCategoryValidator()
        {
            RuleFor(x => x.CategoryId)
                 .NotEmpty().WithMessage("Güncellenecek kategorinin ID bilgisi boş olamaz.")
                 .GreaterThan(0).WithMessage("Geçerli bir kategori ID'si girilmelidir.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Kategori adı boş geçilemez.")
                .MinimumLength(2).WithMessage("Kategori adı en az 2 karakter olmalıdır.")
                .MaximumLength(50).WithMessage("Kategori adı en fazla 50 karakter olabilir.");

            RuleFor(x => x.Description)
                .MaximumLength(200).WithMessage("Açıklama 200 karakterden fazla olamaz.");

            RuleFor(x => x.Status)
                .NotNull().WithMessage("Durum bilgisi belirtilmelidir.");

        }
    }
}
