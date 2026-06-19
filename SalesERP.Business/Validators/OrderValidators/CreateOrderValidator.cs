using FluentValidation;
using SalesERP.DTO.OrderDto;
using SalesERP.Shared.Validators.Order;

namespace SalesERP.Business.Validators.OrderValidators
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

            RuleFor(x => x.Status)
                .NotEmpty().WithMessage("Sipariş durumu belirtilmelidir.");
        }
    }
}
