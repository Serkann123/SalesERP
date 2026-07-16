using FluentValidation;
using System.Linq.Expressions;

namespace SalesERP.Shared.Validators.Payment
{
    public abstract class PaymentValidatorBase<T> : AbstractValidator<T>
    {
        protected void AddCommonRules(
            Expression<Func<T, int?>> invoiceIdSelector,
            Expression<Func<T, DateTime?>> paymentDateSelector,
            Expression<Func<T, decimal?>> amountSelector,
            Expression<Func<T, string?>> paymentTypeSelector,
            Expression<Func<T, string?>> descriptionSelector)
        {
            RuleFor(invoiceIdSelector)
                .NotNull().WithMessage("Fatura seçimi boş geçilemez.")
                .GreaterThan(0).WithMessage("Geçerli bir fatura seçilmelidir.");

            RuleFor(paymentDateSelector)
                .NotNull().WithMessage("Ödeme tarihi boş geçilemez.");

            RuleFor(amountSelector)
                .NotNull().WithMessage("Ödeme tutarı boş bırakılamaz.")
                .GreaterThan(0).WithMessage("Ödeme tutarı 0'dan büyük olmalıdır.");

            RuleFor(paymentTypeSelector)
                .NotEmpty().WithMessage("Ödeme türü seçilmelidir.")
                .NoHtml("Ödeme türü HTML etiketi içeremez.");

            RuleFor(descriptionSelector)
                .NotEmpty().WithMessage("Açıklama boş bırakılamaz.")
                .MaximumLength(500).WithMessage("Açıklama en fazla 500 karakter olabilir.")
                .NoHtml("Açıklama HTML etiketi içeremez.");
        }

        protected void AddIdRule(Expression<Func<T, int>> idSelector)
        {
            RuleFor(idSelector)
                .GreaterThan(0).WithMessage("Geçersiz ödeme ID.");
        }
    }
}