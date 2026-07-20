using SalesERP.UI.Dtos.RoleDto;
using SalesERP.Shared.Validators.RoleValidator;

namespace SalesERP.UI.Validators.RoleValidator
{
    public class CreateRoleValidator : RoleValidatorBase<CreateRoleDto>
    {
        public CreateRoleValidator()
        {
            AddCommonRules(
                x => x.Name,
                x => x.Description
            );
        }
    }
}