using FluentValidation;
using System.Linq.Expressions;

namespace SalesERP.Shared.Validators.StockMovement
{
    public abstract class StockMovementValidatorBase<T> : AbstractValidator<T>
    {
        protected void AddCommonRules(
            Expression<Func<T, int?>> productIdSelector,
            Expression<Func<T, string?>> movementTypeSelector,
            Expression<Func<T, int?>> quantitySelector,
            Expression<Func<T, DateTime?>> dateSelector,
            Expression<Func<T, string?>> descriptionSelector)
        {
            RuleFor(productIdSelector)
                .NotNull().WithMessage("Ürün seçimi boş geçilemez.")
                .GreaterThan(0).WithMessage("Geçerli bir ürün seçilmelidir.");

            RuleFor(movementTypeSelector)
                .NotEmpty().WithMessage("Hareket türü seçilmelidir.")
                .NoHtml("Hareket türü HTML etiketi içeremez.");

            RuleFor(quantitySelector)
                .NotNull().WithMessage("Miktar boş bırakılamaz.")
                .GreaterThan(0).WithMessage("Miktar 0'dan büyük olmalıdır.");

            RuleFor(dateSelector)
                .NotNull().WithMessage("Tarih boş geçilemez.");

            RuleFor(descriptionSelector)
                .NotEmpty().WithMessage("Açıklama boş bırakılamaz.")
                .MaximumLength(250).WithMessage("Açıklama en fazla 250 karakter olabilir.")
                .NoHtml("Açıklama HTML etiketi içeremez.");
        }

        protected void AddIdRule(Expression<Func<T, int>> idSelector)
        {
            RuleFor(idSelector)
                .GreaterThan(0).WithMessage("Geçersiz stok hareketi ID.");
        }
    }
}