using FluentValidation;
using SalesERP.Business.Abstract;
using SalesERP.DTO.CustomerDto;
using SalesERP.Shared.Validators.Customer;

namespace SalesERP.Business.Validators.CustomerValidators
{
    public class UpdateCustomerValidator : CustomerValidatorBase<UpdateCustomerDto>
    {
        public UpdateCustomerValidator(ICustomerDal customerDal)
        {
            AddIdRule(x => x.CustomerId);

            AddCommonRules(
                x => x.Name,
                x => x.Phone,
                x => x.Address,
                x => x.City,
                x => x.District,
                x => x.CustomerType);

            RuleFor(x => x.Phone).MustAsync(async (dto,phone,cancellationToken) =>
               {
                   if (string.IsNullOrWhiteSpace(phone))
                       return true;

                   var exists =
                       await customerDal.ExistsByPhoneAsync(
                           phone,
                           dto.CustomerId);

                   return !exists;
               })
               .WithMessage("Bu telefon numarası başka bir müşteride kullanılıyor.");

            RuleFor(x => x.Status)
                .NotNull().WithMessage("Durum bilgisi belirtilmelidir.");
        }
    }
}
