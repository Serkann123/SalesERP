using FluentValidation;
using System.Linq.Expressions;

namespace SalesERP.Shared.Validators.Order
{
    public abstract class OrderValidatorBase<T> : AbstractValidator<T>
    {
        protected void AddCommonRules(
            Expression<Func<T, int?>> customerIdSelector,
            Expression<Func<T, int?>> userIdSelector,
            Expression<Func<T, DateTime?>> orderDateSelector,
            Expression<Func<T, decimal?>> totalAmountSelector,
            Expression<Func<T, string?>> orderStatusSelector,
            Expression<Func<T, string?>> deliveryAddressSelector,
            Expression<Func<T, string?>> descriptionSelector)
        {
            RuleFor(customerIdSelector)
                .NotNull().WithMessage("Müşteri seçmek zorunludur.")
                .GreaterThan(0).WithMessage("Geçerli bir müşteri seçilmelidir.");

            RuleFor(userIdSelector)
                .NotNull().WithMessage("Sorumlu personel seçmek zorunludur.")
                .GreaterThan(0).WithMessage("Geçerli bir sorumlu personel seçilmelidir.");

            RuleFor(orderDateSelector)
                .NotNull().WithMessage("Sipariş tarihi boş geçilemez.");

            RuleFor(totalAmountSelector)
                .NotNull().WithMessage("Toplam tutar boş bırakılamaz.")
                .GreaterThan(0).WithMessage("Toplam tutar 0'dan büyük olmalıdır.");

            RuleFor(orderStatusSelector)
                .NotEmpty().WithMessage("Sipariş durumu seçilmelidir.")
                .NoHtml("Sipariş durumu HTML etiketi içeremez.");

            RuleFor(deliveryAddressSelector)
                .NotEmpty().WithMessage("Teslimat adresi boş bırakılamaz.")
                .MaximumLength(500).WithMessage("Teslimat adresi en fazla 500 karakter olabilir.")
                .NoHtml("Teslimat adresi HTML etiketi içeremez.");

            RuleFor(descriptionSelector)
                .NotEmpty().WithMessage("Açıklama boş bırakılamaz.")
                .MaximumLength(250).WithMessage("Açıklama 250 karakteri geçemez.")
                .NoHtml("Açıklama HTML etiketi içeremez.");
        }

        protected void AddIdRule(Expression<Func<T, int>> idSelector)
        {
            RuleFor(idSelector)
                .GreaterThan(0).WithMessage("Geçersiz sipariş ID.");
        }
    }
}