using FluentValidation;
using SalesERP.DTO.UserDto;
using SalesERP.Shared.Validators.UserValidator;

namespace SalesERP.Business.Validators.UserValidators;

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

        AddOptionalPasswordRule(x => x.Password);

        RuleFor(x => x.Status)
          .NotNull().WithMessage("Durum bilgisi belirtilmelidir.");
    }
}