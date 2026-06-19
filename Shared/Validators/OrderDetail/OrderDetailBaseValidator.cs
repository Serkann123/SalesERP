using FluentValidation;
using System.Linq.Expressions;

namespace SalesERP.Shared.Validators.OrderDetail
{
    public abstract class OrderDetailValidatorBase<T> : AbstractValidator<T>
    {
        protected void AddCommonRules(
            Expression<Func<T, int?>> orderIdSelector,
            Expression<Func<T, int?>> productIdSelector,
            Expression<Func<T, int?>> quantitySelector,
            Expression<Func<T, decimal?>> unitPriceSelector,
            Expression<Func<T, decimal?>> totalPriceSelector)
        {
            RuleFor(orderIdSelector)
                .NotEmpty().WithMessage("Sipariş seçimi boş geçilemez.")
                .GreaterThanOrEqualTo(0).WithMessage("Geçerli bir sipariş seçilmelidir.");

            RuleFor(productIdSelector)
                .NotEmpty().WithMessage("Ürün seçimi boş geçilemez.")
                .GreaterThanOrEqualTo(0).WithMessage("Geçerli bir ürün seçilmelidir.");

            RuleFor(quantitySelector)
                .NotEmpty().WithMessage("Miktar boş bırakılamaz.")
                .GreaterThanOrEqualTo(0).WithMessage("Miktar 0'dan büyük olmalıdır.");

            RuleFor(unitPriceSelector)
                .NotEmpty().WithMessage("Birim fiyat boş bırakılamaz.")
                .GreaterThanOrEqualTo(0).WithMessage("Birim fiyat 0'dan büyük olmalıdır.");

            RuleFor(totalPriceSelector)
                .NotEmpty().WithMessage("Toplam fiyat boş bırakılamaz.")
                .GreaterThanOrEqualTo(0).WithMessage("Toplam fiyat 0'dan büyük olmalıdır.");
        }

        protected void AddIdRule(Expression<Func<T, int>> idSelector)
        {
            RuleFor(idSelector)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Geçersiz sipariş detay ID.");
        }
    }
}