using FluentValidation;
using SalesERP.Shared.Validators;
using System.Linq.Expressions;

namespace SalesERP.Shared.Validators.Invoice
{
    public abstract class InvoiceValidatorBase<T> : AbstractValidator<T>
    {
        protected void AddCommonRules(
            Expression<Func<T, int?>> orderIdSelector,
            Expression<Func<T, string?>> invoiceNumberSelector,
            Expression<Func<T, DateTime?>> dateSelector,
            Expression<Func<T, decimal?>> totalAmountSelector,
            Expression<Func<T, decimal?>> taxAmountSelector,
            Expression<Func<T, decimal?>> netAmountSelector)
        {
            RuleFor(orderIdSelector)
                .NotNull().WithMessage("Sipariş seçimi boş geçilemez.")
                .GreaterThan(0).WithMessage("Geçerli bir sipariş seçilmelidir.");

            RuleFor(invoiceNumberSelector)
                .NotEmpty().WithMessage("Fatura numarası boş geçilemez.")
                .MaximumLength(50).WithMessage("Fatura numarası en fazla 50 karakter olabilir.")
                .NoHtml("Fatura numarası HTML etiketi içeremez.");

            RuleFor(dateSelector)
                .NotNull().WithMessage("Fatura tarihi boş geçilemez.");

            RuleFor(totalAmountSelector)
                .NotNull().WithMessage("Toplam tutar boş bırakılamaz.")
                .GreaterThan(0).WithMessage("Toplam tutar 0'dan büyük olmalıdır.");

            RuleFor(taxAmountSelector)
                .NotNull().WithMessage("Vergi tutarı boş bırakılamaz.")
                .GreaterThanOrEqualTo(0).WithMessage("Vergi tutarı negatif olamaz.");

            RuleFor(netAmountSelector)
                .NotNull().WithMessage("Net tutar boş bırakılamaz.")
                .GreaterThan(0).WithMessage("Net tutar 0'dan büyük olmalıdır.");
        }

        protected void AddIdRule(Expression<Func<T, int>> idSelector)
        {
            RuleFor(idSelector)
                .GreaterThan(0)
                .WithMessage("Geçersiz fatura ID'si.");
        }
    }
}