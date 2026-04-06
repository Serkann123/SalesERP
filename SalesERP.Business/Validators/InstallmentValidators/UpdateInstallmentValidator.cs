
using FluentValidation;
using SalesERP.DTO.InstallmentDto;

namespace SalesERP.Business.Validators.InstallmentValidators
{
    public class UpdateInstallmentValidator : AbstractValidator<UpdateInstallmentDto>
    {
        public UpdateInstallmentValidator()
        {
            RuleFor(x => x.InstallmentId)
                .NotEmpty().WithMessage("Güncellenecek taksit ID'si belirtilmelidir.")
                .GreaterThan(0).WithMessage("Geçersiz taksit ID'si.");

            RuleFor(x => x.InvoiceId)
                .GreaterThan(0).WithMessage("Geçerli bir fatura seçilmelidir.");

            RuleFor(x => x.InstallmentNumber)
                .InclusiveBetween(1, 120).WithMessage("Taksit numarası 1 ile 120 arasında olmalıdır.");

            RuleFor(x => x.Amount)
                .GreaterThan(0).WithMessage("Taksit tutarı 0'dan büyük olmalıdır.");

            RuleFor(x => x.DueDate)
                .NotEmpty().WithMessage("Vade tarihi boş geçilemez.");

            RuleFor(x => x.IsPaid)
                .NotNull().WithMessage("Ödeme durumu belirtilmelidir.");

            RuleFor(x => x.Status)
                .NotNull().WithMessage("Genel durum belirtilmelidir.");
        }
    }
}
