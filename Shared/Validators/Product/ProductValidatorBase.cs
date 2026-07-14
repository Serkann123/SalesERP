using FluentValidation;
using System.Linq.Expressions;

namespace SalesERP.Shared.Validators.Product
{
    public abstract class ProductValidatorBase<T> : AbstractValidator<T>
    {
        protected void AddCommonRules(
            Expression<Func<T, string?>> nameSelector,
            Expression<Func<T, decimal?>> priceSelector,
            Expression<Func<T, string?>> imageUrlSelector,
            Expression<Func<T, int?>> categoryIdSelector,
            Expression<Func<T, int?>> stockQuantitySelector,
            Expression<Func<T, string?>> descriptionSelector)
        {
            RuleFor(nameSelector)
                .NotEmpty().WithMessage("Ürün adı boş olamaz.")
                .MinimumLength(2).WithMessage("Ürün adı en az 2 karakter olmalıdır.")
                .MaximumLength(150).WithMessage("Ürün adı en fazla 150 karakter olabilir.");

            RuleFor(priceSelector)
                .NotNull().WithMessage("Fiyat boş bırakılamaz.")
                .GreaterThanOrEqualTo(0).WithMessage("Fiyat 0'dan büyük olmalıdır.");

            RuleFor(imageUrlSelector)
                .MaximumLength(500).WithMessage("Görsel yolu en fazla 500 karakter olabilir.");

            RuleFor(categoryIdSelector)
                .NotNull().WithMessage("Kategori seçmek zorunludur.")
                .GreaterThanOrEqualTo(0).WithMessage("Kategori seçmek zorunludur.");

            RuleFor(stockQuantitySelector)
                .NotNull().WithMessage("Stok miktarı boş bırakılamaz.")
                .GreaterThanOrEqualTo(0).WithMessage("Stok miktarı negatif olamaz.");

            RuleFor(descriptionSelector)
                .MaximumLength(500).WithMessage("Açıklama en fazla 500 karakter olabilir.");
        }

        protected void AddIdRule(Expression<Func<T, int>> idSelector)
        {
            RuleFor(idSelector)
                .GreaterThan(0).WithMessage("Geçerli bir Id giriniz");
        }
    }
}