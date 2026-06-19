using FluentValidation;
using SalesERP.DTO.OrderDto;
using SalesERP.Shared.Validators.Order;

namespace SalesERP.Business.Validators.OrderValidators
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

            RuleFor(x => x.Status)
                .NotNull().WithMessage("Sipariş durumu belirtilmelidir.");
        }
    }
}
