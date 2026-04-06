using FluentValidation;
using SalesERP.DTO.UserDto;

namespace SalesERP.Business.Validators.UserValidators
{
    public class CreateUserValidator : AbstractValidator<CreateUserDto>
    {
        public CreateUserValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Ad Soyad alanı boş geçilemez.")
                .MinimumLength(5).WithMessage("Ad Soyad en az 5 karakter olmalıdır.")
                .MaximumLength(100).WithMessage("Ad Soyad en fazla 100 karakter olabilir.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("E-posta adresi gereklidir.")
                .EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz.");

            RuleFor(x => x.PasswordHash)
                .NotEmpty().WithMessage("Şifre alanı boş bırakılamaz.")
                .MinimumLength(6).WithMessage("Şifre en az 6 karakter olmalıdır.");

            RuleFor(x => x.Phone)
                .MaximumLength(20).WithMessage("Telefon numarası 20 karakteri geçemez.");

            RuleFor(x => x.RoleId)
                .GreaterThan(0).WithMessage("Lütfen kullanıcıya bir rol atayınız.");

            RuleFor(x => x.Status)
                .NotNull().WithMessage("Durum bilgisi belirtilmelidir.");
        }
    }
}
