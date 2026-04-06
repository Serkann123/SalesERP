using FluentValidation;
using SalesERP.DTO.InvoiceDto;

namespace SalesERP.Business.Validators.InvoiceValidators
{
    public class CreateInvoiceValidator : AbstractValidator<CreateInvoiceDto>
    {
        public CreateInvoiceValidator()
        {
            RuleFor(x => x.OrderId)
                .GreaterThan(0).WithMessage("Faturanın bağlanacağı geçerli bir sipariş seçilmelidir.");

            RuleFor(x => x.InvoiceNumber)
                .NotEmpty().WithMessage("Fatura numarası boş geçilemez.")
                .MaximumLength(20).WithMessage("Fatura numarası en fazla 20 karakter olabilir.");

            RuleFor(x => x.Date)
                .NotEmpty().WithMessage("Fatura tarihi boş geçilemez.");

            RuleFor(x => x.TotalAmount)
                .GreaterThan(0).WithMessage("Toplam tutar 0'dan büyük olmalıdır.");

            RuleFor(x => x.TaxAmount)
                .GreaterThanOrEqualTo(0).WithMessage("Vergi tutarı negatif olamaz.");

            RuleFor(x => x.NetAmount)
                .GreaterThan(0).WithMessage("Net tutar 0'dan büyük olmalıdır.");

            RuleFor(x => x.InvoiceStatus)
                .NotEmpty().WithMessage("Fatura süreç durumu belirtilmelidir.");

            RuleFor(x => x.Status)
                .NotNull().WithMessage("Sistem kayıt durumu belirtilmelidir.");
        }
    }
}
