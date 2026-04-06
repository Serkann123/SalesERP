using FluentValidation;
using SalesERP.DTO.OrderDto;

namespace SalesERP.Business.Validators.OrderValidators
{
    public class CreateOrderValidator : AbstractValidator<CreateOrderDto>
    {
        public CreateOrderValidator()
        {
            RuleFor(x => x.CustomerId)
                .GreaterThan(0).WithMessage("Siparişin atanacağı geçerli bir müşteri seçilmelidir.");

            RuleFor(x => x.UserId)
                .GreaterThan(0).WithMessage("Siparişi oluşturan kullanıcı bilgisi gereklidir.");

            RuleFor(x => x.OrderDate)
                .NotEmpty().WithMessage("Sipariş tarihi boş geçilemez.");

            RuleFor(x => x.TotalAmount)
                .GreaterThanOrEqualTo(0).WithMessage("Toplam tutar negatif olamaz.");

            RuleFor(x => x.Status)
                .NotEmpty().WithMessage("Sipariş durumu belirtilmelidir.");

            RuleFor(x => x.DeliveryAddress)
                .NotEmpty().WithMessage("Teslimat adresi boş bırakılamaz.")
                .MaximumLength(500).WithMessage("Teslimat adresi en fazla 500 karakter olabilir.");

            RuleFor(x => x.Description)
                .MaximumLength(250).WithMessage("Açıklama 250 karakteri geçemez.");
        }
    }
}
