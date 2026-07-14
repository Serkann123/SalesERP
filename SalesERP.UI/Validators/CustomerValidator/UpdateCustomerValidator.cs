using SalesERP.Shared.Validators.Customer;
using SalesERP.UI.Dtos.CustomerDto;

namespace SalesERP.UI.Validators.CustomerValidator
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
                x => x.District,
                x => x.CustomerType);
        }
    }
}
