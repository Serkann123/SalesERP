using FluentValidation;
using SalesERP.DTO.RoleDto;

namespace SalesERP.Business.Validators.RoleValidators
{
    public class CreateRoleValidator : AbstractValidator<CreateRoleDto>
    {
        public CreateRoleValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Rol adı boş geçilemez.")
                .MinimumLength(3).WithMessage("Rol adı en az 3 karakter olmalıdır.")
                .MaximumLength(50).WithMessage("Rol adı en fazla 50 karakter olabilir.");

            RuleFor(x => x.Name)
                .Matches("^[a-zA-Z0-9_ ]+$")
                .WithMessage("Rol adı sadece harf, rakam ve boşluk içerebilir.");

            RuleFor(x => x.Description)
                .MaximumLength(200).WithMessage("Açıklama en fazla 200 karakter olabilir.");
        }
    }
}