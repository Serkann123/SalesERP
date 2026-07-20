using SalesERP.Shared.Validators.UserValidator;
using SalesERP.UI.Dtos.UserDto;

namespace SalesERP.UI.Validators.UserValidator
{
    public class CreateUserValidator : UserValidatorBase<CreateUserDto>
    {
        public CreateUserValidator()
        {
            AddCommonRules(
                 x => x.Name,
                 x => x.Surname,
                 x => x.UserName,
                 x => x.RoleName,
                 x => x.Email,
                 x => x.PhoneNumber);

            AddImageRules(x => x.ImageFile);

            AddRequiredPasswordRule(x => x.Password);

        }
    }
}