using FluentValidation;
using System.Linq.Expressions;

namespace SalesERP.Shared.Validators.ProductEntry
{
    public abstract class ProductEntryValidatorBase<T> : AbstractValidator<T>
    {
        protected void AddCommonRules(
            Expression<Func<T, int?>> productIdSelector,
            Expression<Func<T, int?>> quantitySelector,
            Expression<Func<T, DateTime?>> entryDateSelector,
            Expression<Func<T, decimal?>> purchasePriceSelector,
            Expression<Func<T, string?>> supplierNameSelector)
        {
            RuleFor(productIdSelector)
                .NotNull().WithMessage("Ürün seçimi boş geçilemez.")
                .GreaterThan(0).WithMessage("Geçerli bir ürün seçilmelidir.");

            RuleFor(supplierNameSelector)
                .NotEmpty().WithMessage("Tedarikçi adı boş olamaz.")
                .MaximumLength(200).WithMessage("Tedarikçi adı en fazla 200 karakter olabilir.")
                .NoHtml("Tedarikçi adı HTML etiketi içeremez.");

            RuleFor(quantitySelector)
                .NotNull().WithMessage("Miktar boş bırakılamaz.")
                .GreaterThan(0).WithMessage("Miktar 0'dan büyük olmalıdır.");

            RuleFor(purchasePriceSelector)
                .NotNull().WithMessage("Alış fiyatı boş bırakılamaz.")
                .GreaterThan(0).WithMessage("Alış fiyatı 0'dan büyük olmalıdır.");

            RuleFor(entryDateSelector)
                .NotNull().WithMessage("Giriş tarihi boş geçilemez.");
        }

        protected void AddIdRule(Expression<Func<T, int>> idSelector)
        {
            RuleFor(idSelector)
                .GreaterThan(0).WithMessage("Geçersiz stok kabul ID.");
        }
    }
}