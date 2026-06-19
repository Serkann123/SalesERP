using SalesERP.Shared.Validators.StockMovement;
using SalesERP.UI.Dtos.StockMovementDto;

namespace SalesERP.UI.Validators.StockMovementValidator
{
    public class CreateStockMovementValidator
        : StockMovementValidatorBase<CreateStockMovementDto>
    {
        public CreateStockMovementValidator()
        {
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