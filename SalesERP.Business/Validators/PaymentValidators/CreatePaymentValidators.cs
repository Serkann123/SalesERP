using FluentValidation;
using SalesERP.DTO.PaymentDto;

namespace SalesERP.Business.Validators.PaymentValidators
{
    public class CreatePaymentValidators : AbstractValidator<CreatePaymentDto>
    {
        public CreatePaymentValidators()
        {
            RuleFor(x => x.InvoiceId)
                .GreaterThan(0).WithMessage("Ödemenin yapılacağı geçerli bir fatura seçilmelidir.");

            RuleFor(x => x.PaymentDate)
                .NotEmpty().WithMessage("Ödeme tarihi boş geçilemez.");

            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("Ödeme tutarı 0'dan büyük olmalıdır.");

            RuleFor(x => x.PaymentType)
                .NotEmpty().WithMessage("Ödeme türü seçilmelidir.")
                .MaximumLength(50).WithMessage("Ödeme türü 50 karakteri geçemez.");

            RuleFor(x => x.Description)
                .MaximumLength(250).WithMessage("Açıklama en fazla 250 karakter olabilir.");

            RuleFor(x => x.Status)
                .NotNull().WithMessage("Kayıt durumu belirtilmelidir.");
        }
    }
}
