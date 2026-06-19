using SalesERP.Shared.Validators.Invoice;
using SalesERP.UI.Dtos.InvoiceDto;

namespace SalesERP.UI.Validators.InvoiceValidator
{
    public class CreateInvoiceValidator : InvoiceValidatorBase<CreateInvoiceDto>
    {
        public CreateInvoiceValidator()
        {
            AddCommonRules(
                x => x.OrderId,
                x => x.InvoiceNumber,
                x => x.Date,
                x => x.TotalAmount,
                x => x.TaxAmount,
                x => x.NetAmount
            );
        }
    }
}