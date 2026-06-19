using FluentValidation;
using SalesERP.DTO.PaymentDto;
using SalesERP.Shared.Validators.Payment;

namespace SalesERP.Business.Validators.PaymentValidators
{
    public class UpdatePaymentValidators : PaymentValidatorBase<UpdatePaymentDto>
    {
        public UpdatePaymentValidators()
        {
            AddIdRule(x => x.PaymentId);

            AddCommonRules(
                x => x.InvoiceId,
                x => x.PaymentDate,
                x => x.Amount,
                x => x.PaymentType,
                x => x.Description
            );

            RuleFor(x => x.Status)
                .NotNull().WithMessage("Kayıt durumu belirtilmelidir.");
        }
    }
}
