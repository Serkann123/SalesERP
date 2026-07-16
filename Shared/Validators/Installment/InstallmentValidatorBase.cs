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
                .NotNull().WithMessage("Fatura seçimi boş geçilemez.")
                .GreaterThan(0).WithMessage("Geçerli bir fatura seçilmelidir.");

            RuleFor(installmentNumberSelector)
                .NotNull().WithMessage("Taksit numarası boş bırakılamaz.")
                .InclusiveBetween(1, 120)
                .WithMessage("Taksit numarası 1 ile 120 arasında olmalıdır.");

            RuleFor(amountSelector)
                .NotNull().WithMessage("Taksit tutarı boş bırakılamaz.")
                .GreaterThan(0)
                .WithMessage("Taksit tutarı 0'dan büyük olmalıdır.");

            RuleFor(dueDateSelector)
                .NotNull().WithMessage("Vade tarihi boş geçilemez.");
        }

        protected void AddIdRule(Expression<Func<T, int>> idSelector)
        {
            RuleFor(idSelector)
                .GreaterThan(0)
                .WithMessage("Geçersiz taksit ID'si.");
        }
    }
}