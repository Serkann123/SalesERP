using FluentValidation;
using SalesERP.DTO.RoleDto;

namespace SalesERP.Business.Validators.RoleValidators
{
    public class UpdateRoleValidator : AbstractValidator<UpdateRoleDto>
    {
        public UpdateRoleValidator()
        {
            RuleFor(x => x.RoleId)
                .NotEmpty().WithMessage("Güncellenecek rol ID'si gereklidir.")
                .GreaterThan(0).WithMessage("Geçersiz rol ID'si.");

            RuleFor(x => x.RoleName)
                .NotEmpty().WithMessage("Rol adı boş bırakılamaz.")
                .MinimumLength(3).WithMessage("Rol adı en az 3 karakter olmalıdır.")
                .MaximumLength(50).WithMessage("Rol adı 50 karakteri geçemez.");

            RuleFor(x => x.Description)
                .MaximumLength(200).WithMessage("Açıklama 200 karakteri geçemez.");

            RuleFor(x => x.Status)
                .NotNull().WithMessage("Durum bilgisi belirtilmelidir.");
        }
    }
}