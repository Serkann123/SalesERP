using SalesERP.Shared.Validators.StockMovement;
using SalesERP.UI.Dtos.StockMovementDto;

namespace SalesERP.UI.Validators.StockMovementValidator
{
    public class UpdateStockMovementValidator
        : StockMovementValidatorBase<UpdateStockMovementDto>
    {
        public UpdateStockMovementValidator()
        {
            AddIdRule(x => x.StockMovementId);

            AddCommonRules(
                x => x.ProductId,
                x => x.MovementType,
                x => x.Quantity,
                x => x.Date,
                x => x.Description
            );
        }
    }
}