using SalesERP.Shared.Validators.Invoice;
using SalesERP.UI.Dtos.InvoiceDto;

namespace SalesERP.UI.Validators.InvoiceValidator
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
        }
    }
}