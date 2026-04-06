using FluentValidation;
using SalesERP.DTO.UserDto;

namespace SalesERP.Business.Validators.UserValidators
{
    public class UpdateUserValidator : AbstractValidator<UpdateUserDto>
    {
        public UpdateUserValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("Güncellenecek kullanıcı ID'si gereklidir.")
                .GreaterThan(0).WithMessage("Geçersiz kullanıcı ID'si.");

            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Ad Soyad boş bırakılamaz.")
                .MaximumLength(100).WithMessage("Ad Soyad 100 karakteri geçemez.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("E-posta adresi boş bırakılamaz.")
                .EmailAddress().WithMessage("Geçerli bir e-posta adresi giriniz.");

            RuleFor(x => x.RoleId)
                .GreaterThan(0).WithMessage("Geçerli bir rol ID'si belirtilmelidir.");

            RuleFor(x => x.Status)
                .NotNull().WithMessage("Durum bilgisi belirtilmelidir.");
        }
    }
}
