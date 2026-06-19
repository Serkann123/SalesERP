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
                .NotEmpty().WithMessage("Müşteri seçmek zorunludur.")
                .GreaterThanOrEqualTo(0).WithMessage("Müşteri seçmek zorunludur.");

            RuleFor(userIdSelector)
                .NotEmpty().WithMessage("Sorumlu personel seçmek zorunludur.")
                .GreaterThanOrEqualTo(0).WithMessage("Sorumlu personel seçmek zorunludur.");

            RuleFor(orderDateSelector)
                .NotEmpty().WithMessage("Sipariş tarihi boş geçilemez.");

            RuleFor(totalAmountSelector)
                .NotEmpty().WithMessage("Toplam tutar boş bırakılamaz.")
                .GreaterThanOrEqualTo(0).WithMessage("Toplam tutar negatif olamaz.");

            RuleFor(orderStatusSelector)
                .NotEmpty().WithMessage("Sipariş durumu seçilmelidir.");

            RuleFor(deliveryAddressSelector)
                .NotEmpty().WithMessage("Teslimat adresi boş bırakılamaz.")
                .MaximumLength(500).WithMessage("Teslimat adresi en fazla 500 karakter olabilir.");

            RuleFor(descriptionSelector)
                .NotEmpty().WithMessage("Açıklama boş bırakılamaz.")
                .MaximumLength(250).WithMessage("Açıklama 250 karakteri geçemez.");
        }

        protected void AddIdRule(Expression<Func<T, int>> idSelector)
        {
            RuleFor(idSelector)
                .NotEmpty().WithMessage("Güncellenecek sipariş ID'si belirtilmelidir.")
                .GreaterThanOrEqualTo(0).WithMessage("Geçersiz sipariş ID.");
        }
    }
}