using FluentValidation;
using SalesERP.DTO.OrderDetailDto;

namespace SalesERP.Business.Validators.OrderDetailValidators
{
    public class CreateOrderDetailValidator : AbstractValidator<CreateOrderDetailDto>
    {
        public CreateOrderDetailValidator()
        {
            RuleFor(x => x.OrderId)
                .GreaterThan(0).WithMessage("Geçerli bir sipariş seçilmelidir.");

            RuleFor(x => x.ProductId)
                .GreaterThan(0).WithMessage("Geçerli bir ürün seçilmelidir.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("Miktar en az 1 olmalıdır.");

            RuleFor(x => x.UnitPrice)
                .GreaterThan(0).WithMessage("Birim fiyat 0'dan büyük olmalıdır.");

            RuleFor(x => x.TotalPrice)
                .GreaterThan(0).WithMessage("Toplam fiyat 0'dan büyük olmalıdır.");

            RuleFor(x => x.Status)
                .NotNull().WithMessage("Kayıt durumu belirtilmelidir.");
        }
    }
}
