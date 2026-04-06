using FluentValidation;
using SalesERP.DTO.PaymentDto;

namespace SalesERP.Business.Validators.PaymentValidators
{
    public class UpdatePaymentValidators : AbstractValidator<UpdatePaymentDto>
    {
        public UpdatePaymentValidators()
        {
            RuleFor(x => x.PaymentId)
                .NotEmpty().WithMessage("Güncellenecek ödeme ID'si belirtilmelidir.")
                .GreaterThan(0).WithMessage("Geçersiz ödeme ID'si.");

            RuleFor(x => x.InvoiceId)
                .GreaterThan(0).WithMessage("Geçerli bir fatura ID'si belirtilmelidir.");

            RuleFor(x => x.PaymentDate)
                .NotEmpty().WithMessage("Ödeme tarihi gereklidir.");

            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("Ödeme tutarı 0'dan büyük olmalıdır.");

            RuleFor(x => x.PaymentType)
                .NotEmpty().WithMessage("Ödeme türü boş bırakılamaz.");

            RuleFor(x => x.Status)
                .NotNull().WithMessage("Kayıt durumu belirtilmelidir.");
        }
    }
}
