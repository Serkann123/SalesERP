using FluentValidation;
using SalesERP.DTO.StockMovementDto;
using SalesERP.Shared.Validators.StockMovement;

namespace SalesERP.Business.Validators.StockMovementValidators
{
    public class UpdateStockMovementValidator : StockMovementValidatorBase<UpdateStockMovementDto>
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

            RuleFor(x => x.Status)
                    .NotNull().WithMessage("Durum bilgisi belirtilmelidir.");
        }
    }
}
