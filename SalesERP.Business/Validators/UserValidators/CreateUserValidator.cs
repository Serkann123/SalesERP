using SalesERP.DTO.UserDto;
using SalesERP.Shared.Validators.UserValidator;

namespace SalesERP.Business.Validators.UserValidators;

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

        AddRequiredPasswordRule(x => x.Password);
    }
}