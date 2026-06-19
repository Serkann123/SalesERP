using FluentValidation;
using SalesERP.DTO.InstallmentDto;
using SalesERP.Shared.Validators.Installment;

namespace SalesERP.Business.Validators.InstallmentValidators
{
    public class UpdateInstallmentValidator : InstallmentValidatorBase<UpdateInstallmentDto>
    {
        public UpdateInstallmentValidator()
        {
            // Update işlemi için ID kontrolü
            AddIdRule(x => x.InstallmentId);

            // Ortak kurallar
            AddCommonRules(
                x => x.InvoiceId,
                x => x.InstallmentNumber,
                x => x.Amount,
                x => x.DueDate
            );

            RuleFor(x => x.IsPaid)
                 .NotNull().WithMessage("Ödeme durumu belirtilmelidir.");

            RuleFor(x => x.Status)
                 .NotNull().WithMessage("Durum bilgisi belirtilmelidir.");
        }
    }
}