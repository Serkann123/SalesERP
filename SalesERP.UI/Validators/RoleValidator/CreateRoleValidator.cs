using FluentValidation;
using SalesERP.UI.Dtos.RoleDto;

namespace SalesERP.UI.Validators.RoleValidator
{
    public class CreateRoleValidator : AbstractValidator<CreateRoleDto>
    {
        public CreateRoleValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Rol Adı zorunludur.");

            RuleFor(x => x.Description)
                .MaximumLength(200).WithMessage("Açıklama 200 karakterden fazla olamaz");
        }
    }
}