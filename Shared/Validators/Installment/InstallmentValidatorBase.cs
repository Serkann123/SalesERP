using FluentValidation;
using System.Linq.Expressions;

namespace SalesERP.Shared.Validators.Installment
{
    public abstract class InstallmentValidatorBase<T> : AbstractValidator<T>
    {
        protected void AddCommonRules(
            Expression<Func<T, int?>> invoiceIdSelector,
            Expression<Func<T, int?>> installmentNumberSelector,
            Expression<Func<T, decimal?>> amountSelector,
            Expression<Func<T, DateTime?>> dueDateSelector)
        {
            RuleFor(invoiceIdSelector)
                .NotEmpty().WithMessage("Fatura seçimi boş geçilemez.")
                .GreaterThanOrEqualTo(0).WithMessage("Geçerli bir fatura seçilmelidir.");

            RuleFor(installmentNumberSelector)
                .NotEmpty().WithMessage("Taksit numarası boş bırakılamaz.")
                .InclusiveBetween(1, 120).WithMessage("Taksit numarası 1 ile 120 arasında olmalıdır.");

            RuleFor(amountSelector)
                .NotEmpty().WithMessage("Taksit tutarı boş bırakılamaz.")
                .GreaterThanOrEqualTo(0).WithMessage("Taksit tutarı negatif olamaz (0 veya daha büyük olmalıdır).");

            RuleFor(dueDateSelector)
                .NotEmpty().WithMessage("Vade tarihi boş geçilemez.");
        }

        protected void AddIdRule(Expression<Func<T, int>> idSelector)
        {
            RuleFor(idSelector)
                .GreaterThanOrEqualTo(0).WithMessage("Geçersiz taksit ID'si.");
        }
    }
}