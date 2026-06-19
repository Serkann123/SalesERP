using FluentValidation;
using SalesERP.DTO.PaymentDto;
using SalesERP.Shared.Validators.Payment;

namespace SalesERP.Business.Validators.PaymentValidators
{
    public class CreatePaymentValidators : PaymentValidatorBase<CreatePaymentDto>
    {
        public CreatePaymentValidators()
        {
            AddCommonRules(
                x => (int?)x.InvoiceId,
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
