using FluentValidation;
using SalesERP.UI.Dtos.RoleDto;

namespace SalesERP.UI.Validators.RoleValidator
{
    public class UpdateRoleValidator:AbstractValidator<UpdateRoleDto>
    {
        public UpdateRoleValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Geçerli bir Id giriniz.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Rol Adı zorunludur.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Açıklama boş bırakılamaz.")
                .MaximumLength(200).WithMessage("Açıklama 200 karakterden fazla olamaz");
        }
    }
}
