using FluentValidation;
using SalesERP.DTO.RolesDto;
using SalesERP.Shared.Validators.RoleValidator;

namespace SalesERP.Business.Validators.RoleValidators;

public class UpdateRoleValidator : RoleValidatorBase<UpdateRoleDto>
{
    public UpdateRoleValidator()
    {
        AddIdRule(x => x.Id);

        AddCommonRules(
            x => x.Name,
            x => x.Description);

        RuleFor(x => x.Status)
            .NotNull().WithMessage("Durum bilgisi belirtilmelidir.");
    }
}