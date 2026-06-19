
using FluentValidation;
using SalesERP.DTO.InvoiceDto;
using SalesERP.Shared.Validators.Invoice;

namespace SalesERP.Business.Validators.InvoiceValidators
{
    public class UpdateInvoiceValidator : InvoiceValidatorBase<UpdateInvoiceDto>
    {
        public UpdateInvoiceValidator()
        {
            AddIdRule(x => x.InvoiceId);

            AddCommonRules(
                x => x.OrderId,
                x => x.InvoiceNumber,
                x => x.Date,
                x => x.TotalAmount,
                x => x.TaxAmount,
                x => x.NetAmount
            );

            RuleFor(x => x.InvoiceStatus)
                .NotNull().WithMessage("Fatura süreç durumu belirtilmelidir.");

            RuleFor(x => x.Status)
                .NotNull().WithMessage("Sistem kayıt durumu belirtilmelidir.");
        }
    }
}