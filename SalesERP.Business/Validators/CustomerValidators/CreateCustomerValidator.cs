using FluentValidation;
using SalesERP.Business.Abstract;
using SalesERP.DTO.CustomerDto;
using SalesERP.Shared.Validators.Customer;

namespace SalesERP.Business.Validators.CustomerValidators
{
    public class CreateCustomerValidator : CustomerValidatorBase<CreateCustomerDto>
    {
        public CreateCustomerValidator(ICustomerDal customerDal)
        {
            AddCommonRules(
                x => x.Name,
                x => x.Phone,
                x => x.Address,
                x => x.City,
                x => x.District,
                x => x.CustomerType);

            RuleFor(x => x.Phone)
                .MustAsync(async (phone, cancellationToken) =>
                {
                    if (string.IsNullOrWhiteSpace(phone))
                        return true;

                    var exists =
                        await customerDal.ExistsByPhoneAsync(phone);

                    return !exists;
                })
                .WithMessage("Bu telefon numarası başka bir müşteride kullanılıyor.");
        }
    }
}
