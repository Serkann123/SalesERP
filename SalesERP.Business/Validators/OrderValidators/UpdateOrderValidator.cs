using FluentValidation;
using SalesERP.DTO.OrderDto;

namespace SalesERP.Business.Validators.OrderValidators
{
    public class UpdateOrderValidator : AbstractValidator<UpdateOrderDto>
    {
        public UpdateOrderValidator()
        {
            RuleFor(x => x.OrderId)
                .NotEmpty().WithMessage("Güncellenecek sipariş ID'si belirtilmelidir.")
                .GreaterThan(0).WithMessage("Geçersiz sipariş ID'si.");

            RuleFor(x => x.CustomerId)
                .GreaterThan(0).WithMessage("Geçerli bir müşteri seçilmelidir.");

            RuleFor(x => x.UserId)
                .GreaterThan(0).WithMessage("Kullanıcı bilgisi gereklidir.");

            RuleFor(x => x.TotalAmount)
                .GreaterThanOrEqualTo(0).WithMessage("Toplam tutar negatif olamaz.");

            RuleFor(x => x.Status)
                .NotEmpty().WithMessage("Sipariş durumu belirtilmelidir.");

            RuleFor(x => x.DeliveryAddress)
                .NotEmpty().WithMessage("Teslimat adresi gereklidir.");
        }
    }
}
