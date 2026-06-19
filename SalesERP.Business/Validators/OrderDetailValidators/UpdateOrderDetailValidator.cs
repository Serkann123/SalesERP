using FluentValidation;
using SalesERP.DTO.OrderDetailDto;
using SalesERP.Shared.Validators.OrderDetail;

namespace SalesERP.Business.Validators.OrderDetailValidators
{
    public class UpdateOrderDetailValidator : OrderDetailValidatorBase<UpdateOrderDetailDto>
    {
        public UpdateOrderDetailValidator()
        {
            AddIdRule(x => x.OrderDetailId);

            AddCommonRules(
                x => x.OrderId,
                x => x.ProductId,
                x => x.Quantity,
                x => x.UnitPrice,
                x => x.TotalPrice
            );

            RuleFor(x => x.Status)
                .NotNull().WithMessage("Kayıt durumu belirtilmelidir.");
        }
    }
}
