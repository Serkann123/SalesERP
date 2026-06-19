using SalesERP.Shared.Validators.Order;
using SalesERP.UI.Dtos.OrderDto;

namespace SalesERP.UI.Validators.OrderValidator
{
    public class CreateOrderValidator : OrderValidatorBase<CreateOrderDto>
    {
        public CreateOrderValidator()
        {
            AddCommonRules(
                x => x.CustomerId,
                x => x.UserId,
                x => x.OrderDate,
                x => x.TotalAmount,
                x => x.OrderStatus,
                x => x.DeliveryAddress,
                x => x.Description
            );
        }
    }
}