using FluentValidation;
using SalesERP.UI.Dtos.UserDto;

namespace SalesERP.UI.Validators.UserValidator
{
    public class UpdateUserValidator : AbstractValidator<UpdateUserDto>
    {
        public UpdateUserValidator()
        {
            RuleFor(x => x.Id)
              .GreaterThan(0).WithMessage("Geçerli bir Id giriniz.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Ad alanı zorunludur.")
                .MaximumLength(50).WithMessage("Ad en fazla 50 karakter olabilir.");

            RuleFor(x => x.Surname)
                .NotEmpty().WithMessage("Soyad alanı zorunludur.")
                .MaximumLength(50).WithMessage("Soyad en fazla 50 karakter olabilir.");

            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("Kullanıcı adı zorunludur.")
                .MaximumLength(30).WithMessage("Kullanıcı adı en fazla 30 karakter olabilir.");

            RuleFor(x => x.RoleName)
                .NotEmpty().WithMessage("Rol seçimi zorunludur.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email alanı zorunludur.")
                .EmailAddress().WithMessage("Geçerli bir email adresi giriniz.");

            RuleFor(x => x.Password)
              .MinimumLength(6).WithMessage("Şifre en az 6 karakter olmalıdır.")
              .Must(password => password.Any(char.IsUpper))
              .WithMessage("Şifre en az 1 büyük harf içermelidir.")
              .Must(password => password.Any(char.IsLower))
              .WithMessage("Şifre en az 1 küçük harf içermelidir.")
              .Must(password => password.Any(char.IsDigit))
              .WithMessage("Şifre en az 1 rakam içermelidir.")
              .Must(password => password.Any(ch => !char.IsLetterOrDigit(ch)))
              .WithMessage("Şifre en az 1 özel karakter içermelidir.")
              .When(x => !string.IsNullOrWhiteSpace(x.Password));

            RuleFor(x => x.PhoneNumber)
                .NotEmpty().WithMessage("Telefon numarası zorunludur.")
                .Matches(@"^\+?\d{10,15}$")
                .WithMessage("Geçerli bir telefon numarası giriniz.");

            RuleFor(x => x.ImageFile)
                .Must(file =>
                {
                    if (file == null)
                        return true;

                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

                    var extension = Path.GetExtension(file.FileName).ToLower();

                    return allowedExtensions.Contains(extension);
                })
                .WithMessage("Sadece .jpg, .jpeg, .png, .webp formatları desteklenir.");

            RuleFor(x => x.ImageFile)
                .Must(file =>
                {
                    if (file == null)
                        return true;

                    return file.Length <= 10 * 1024 * 1024;
                })
                .WithMessage("Dosya boyutu en fazla 10 MB olabilir.");
        }
    }
}
