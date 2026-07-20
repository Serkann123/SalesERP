using SalesERP.DTO.RolesDto;
using SalesERP.Shared.Validators.RoleValidator;

namespace SalesERP.Business.Validators.RoleValidators;

public class CreateRoleValidator : RoleValidatorBase<CreateRoleDto>
{
    public CreateRoleValidator()
    {
        AddCommonRules(
            x => x.Name,
            x => x.Description);
    }
}