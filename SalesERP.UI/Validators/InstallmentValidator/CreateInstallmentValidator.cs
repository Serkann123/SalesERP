using FluentValidation;
using SalesERP.UI.Dtos.InstallmentDto;

namespace SalesERP.UI.Validators.InstallmentValidator
{
    public class CreateInstallmentValidator : AbstractValidator<CreateInstallmentDto>
    {
        public CreateInstallmentValidator()
        {
            RuleFor(x => x.InvoiceId)
                .GreaterThan(0).WithMessage("Geçerli bir fatura seçilmelidir.");

            RuleFor(x => x.InstallmentNumber)
                .InclusiveBetween(1, 120).WithMessage("Taksit numarası 1 ile 120 arasında olmalıdır.");

            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("Taksit tutarı 0'dan büyük olmalıdır.");

            RuleFor(x => x.DueDate)
                .NotEmpty().WithMessage("Vade tarihi boş geçilemez.");

        }
    }
}
