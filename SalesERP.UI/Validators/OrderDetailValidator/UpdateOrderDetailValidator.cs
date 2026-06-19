using SalesERP.Shared.Validators.OrderDetail;
using SalesERP.UI.Dtos.OrderDetailDto;

namespace SalesERP.UI.Validators.OrderDetailValidator
{
    public class UpdateOrderDetailValidator
        : OrderDetailValidatorBase<UpdateOrderDetailDto>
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
        }
    }
}