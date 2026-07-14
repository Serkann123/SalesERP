using FluentValidation;
using SalesERP.Entity.Enum;
using System.Linq.Expressions;

namespace SalesERP.Shared.Validators.Customer
{
    public abstract class CustomerValidatorBase<T> : AbstractValidator<T>
    {
        protected void AddCommonRules(
            Expression<Func<T, string?>> nameSelector,
            Expression<Func<T, string?>> phoneSelector,
            Expression<Func<T, string?>> addressSelector,
            Expression<Func<T, string?>> citySelector,
            Expression<Func<T, string?>> districtSelector,
            Expression<Func<T, CustomerTypeEnum>> customerTypeSelector)
        {
            RuleFor(nameSelector)
                .NotEmpty().WithMessage("Müşteri adı boş geçilemez.")
                .MaximumLength(100).WithMessage("Müşteri adı en fazla 100 karakter olabilir.");

            RuleFor(phoneSelector)
                .NotEmpty().WithMessage("Telefon numarası gereklidir.")
                .MaximumLength(20).WithMessage("Telefon numarası çok uzun.");

            RuleFor(addressSelector)
                .NotEmpty().WithMessage("Adres alanı boş bırakılamaz.")
                .MaximumLength(250).WithMessage("Adres en fazla 250 karakter olabilir.");

            RuleFor(citySelector)
                .NotEmpty().WithMessage("Şehir bilgisi girilmelidir.")
                .MaximumLength(50).WithMessage("Şehir bilgisi en fazla 50 karakter olabilir.");

            RuleFor(districtSelector)
                .NotEmpty().WithMessage("İlçe bilgisi girilmelidir.")
                .MaximumLength(50).WithMessage("İlçe bilgisi en fazla 50 karakter olabilir.");

            RuleFor(customerTypeSelector)
            .IsInEnum()
            .WithMessage("Geçerli bir müşteri tipi seçilmelidir.");
        }

        protected void AddIdRule(Expression<Func<T, int>> idSelector)
        {
            RuleFor(idSelector)
                .GreaterThan(0)
                .WithMessage("Güncellenecek müşteri ID bilgisi eksik veya geçersiz.");
        }
    }
}