using FluentValidation;
using SalesERP.Shared.Validators.Payment;
using SalesERP.UI.Dtos.PaymentDto;

namespace SalesERP.UI.Validators.PaymentValidator
{
    public class CreatePaymentValidator : PaymentValidatorBase<CreatePaymentDto>
    {
        public CreatePaymentValidator()
        {
            AddCommonRules(
                x => (int?)x.InvoiceId,
                x => x.PaymentDate,
                x => x.Amount,
                x => x.PaymentType,
                x => x.Description
            );
        }
    }
}
