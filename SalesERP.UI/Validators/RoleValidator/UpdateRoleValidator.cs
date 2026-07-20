using SalesERP.UI.Dtos.RoleDto;
using SalesERP.Shared.Validators.RoleValidator;

namespace SalesERP.UI.Validators.RoleValidator
{
    public class UpdateRoleValidator : RoleValidatorBase<UpdateRoleDto>
    {
        public UpdateRoleValidator()
        {
            AddIdRule(x => x.Id);

            AddCommonRules(
                x => x.Name,
                x => x.Description
            );
        }
    }
}