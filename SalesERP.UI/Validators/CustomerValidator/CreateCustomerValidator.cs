using FluentValidation;
using SalesERP.UI.Dtos.CustomerDto;

namespace SalesERP.UI.Validators.CustomerValidator
{
    public class CreateCustomerValidator : AbstractValidator<CreateCustomerDto>
    {
        public CreateCustomerValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Müşteri adı boş geçilemez.")
                .MaximumLength(100).WithMessage("Müşteri adı en fazla 100 karakter olabilir.");

            RuleFor(x => x.Phone)
                .NotEmpty().WithMessage("Telefon numarası gereklidir.")
                .MaximumLength(20).WithMessage("Telefon numarası çok uzun.");

            RuleFor(x => x.Address)
                .NotEmpty().WithMessage("Adres alanı boş bırakılamaz.")
                .MaximumLength(250).WithMessage("Adres en fazla 250 karakter olabilir.");

            RuleFor(x => x.City)
                .NotEmpty().WithMessage("Şehir bilgisi girilmelidir.");

            RuleFor(x => x.District)
                .NotEmpty().WithMessage("İlçe bilgisi girilmelidir.");
        }
    }
}
