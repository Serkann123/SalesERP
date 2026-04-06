
using FluentValidation;
using SalesERP.DTO.InvoiceDto;

namespace SalesERP.Business.Validators.InvoiceValidators
{
    public class UpdateInvoiceValidator : AbstractValidator<UpdateInvoiceDto>
    {
        public UpdateInvoiceValidator()
        {
            RuleFor(x => x.InvoiceId)
                .NotEmpty().WithMessage("Güncellenecek fatura ID'si gereklidir.")
                .GreaterThan(0).WithMessage("Geçersiz fatura ID'si.");

            RuleFor(x => x.OrderId)
                .GreaterThan(0).WithMessage("Geçerli bir sipariş ID'si belirtilmelidir.");

            RuleFor(x => x.InvoiceNumber)
                .NotEmpty().WithMessage("Fatura numarası boş geçilemez.")
                .MaximumLength(20).WithMessage("Fatura numarası 20 karakteri geçemez.");

            RuleFor(x => x.TotalAmount)
                .GreaterThan(0).WithMessage("Toplam tutar 0'dan büyük olmalıdır.");

            RuleFor(x => x.InvoiceStatus)
                .NotEmpty().WithMessage("Fatura süreç durumu boş bırakılamaz.");

            RuleFor(x => x.Status)
                .NotNull().WithMessage("Kayıt durumu belirtilmelidir.");
        }
    }
}