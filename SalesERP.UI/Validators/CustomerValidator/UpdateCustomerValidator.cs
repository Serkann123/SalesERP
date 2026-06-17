using FluentValidation;
using SalesERP.UI.Dtos.CustomerDto;

namespace SalesERP.UI.Validators.CustomerValidator
{
    public class UpdateCustomerValidator : AbstractValidator<UpdateCustomerDto>
    {
        public UpdateCustomerValidator()
        {
            RuleFor(x => x.CustomerId)
                .NotEmpty().WithMessage("Güncellenecek müşterinin ID bilgisi eksik.")
                .GreaterThan(0).WithMessage("Geçersiz müşteri ID'si.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Müşteri adı boş geçilemez.")
                .MaximumLength(100).WithMessage("Müşteri adı en fazla 100 karakter olabilir.");

            RuleFor(x => x.Phone)
                .NotEmpty().WithMessage("Telefon numarası gereklidir.");

            RuleFor(x => x.Address)
                .NotEmpty().WithMessage("Adres alanı boş bırakılamaz.");

            RuleFor(x => x.City)
                .NotEmpty().WithMessage("Şehir bilgisi gereklidir.");

            RuleFor(x => x.District)
                .NotEmpty().WithMessage("İlçe bilgisi gereklidir.");
        }
    }
}
