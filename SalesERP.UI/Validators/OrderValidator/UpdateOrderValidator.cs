using SalesERP.Shared.Validators.Order;
using SalesERP.UI.Dtos.OrderDto;

namespace SalesERP.UI.Validators.OrderValidator
{
    public class UpdateOrderValidator : OrderValidatorBase<UpdateOrderDto>
    {
        public UpdateOrderValidator()
        {
            AddIdRule(x => x.OrderId);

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