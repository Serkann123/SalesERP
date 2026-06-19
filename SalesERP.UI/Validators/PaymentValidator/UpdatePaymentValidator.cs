using SalesERP.Shared.Validators.Payment;
using SalesERP.UI.Dtos.PaymentDto;

namespace SalesERP.UI.Validators.PaymentValidator
{
    public class UpdatePaymentValidator : PaymentValidatorBase<UpdatePaymentDto>
    {
        public UpdatePaymentValidator()
        {
            AddIdRule(x => x.PaymentId);

            AddCommonRules(
                x => x.InvoiceId,
                x => x.PaymentDate,
                x => x.Amount,
                x => x.PaymentType,
                x => x.Description
            );
        }
    }
}