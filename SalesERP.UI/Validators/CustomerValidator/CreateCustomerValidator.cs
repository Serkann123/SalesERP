using SalesERP.Shared.Validators.Customer;
using SalesERP.UI.Dtos.CustomerDto;

namespace SalesERP.UI.Validators.CustomerValidator
{
    public class CreateCustomerValidator : CustomerValidatorBase<CreateCustomerDto>
    {
        public CreateCustomerValidator()
        {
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
