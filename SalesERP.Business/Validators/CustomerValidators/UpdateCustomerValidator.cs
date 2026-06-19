using FluentValidation;
using SalesERP.DTO.CustomerDto;
using SalesERP.Shared.Validators.Customer;

namespace SalesERP.Business.Validators.CustomerValidators
{
    public class UpdateCustomerValidator : CustomerValidatorBase<UpdateCustomerDto>
    {
        public UpdateCustomerValidator()
        {
            AddIdRule(x => x.CustomerId);

            AddCommonRules(
                x => x.Name,
                x => x.Phone,
                x => x.Address,
                x => x.City,
                x => x.District);

            RuleFor(x => x.Status)
                .NotNull().WithMessage("Durum bilgisi belirtilmelidir.");
        }
    }
}
