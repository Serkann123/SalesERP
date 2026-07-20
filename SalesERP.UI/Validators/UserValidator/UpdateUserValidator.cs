using SalesERP.Shared.Validators.UserValidator;
using SalesERP.UI.Dtos.UserDto;

namespace SalesERP.UI.Validators.UserValidator
{
    public class UpdateUserValidator : UserValidatorBase<UpdateUserDto>
    {
        public UpdateUserValidator()
        {
            AddIdRule(x => x.Id);

            AddCommonRules(
                 x => x.Name,
                 x => x.Surname,
                 x => x.UserName,
                 x => x.RoleName,
                 x => x.Email,
                 x => x.PhoneNumber);

            AddImageRules(x => x.ImageFile);

            AddOptionalPasswordRule(x => x.Password);
        }
    }
}
