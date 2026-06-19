using FluentValidation;
using SalesERP.DTO.StockMovementDto;
using SalesERP.Shared.Validators.StockMovement;

namespace SalesERP.Business.Validators.StockMovementValidators
{
    public class CreateStockMovementValidator : StockMovementValidatorBase<CreateStockMovementDto>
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

            RuleFor(x => x.Status)
                .NotNull().WithMessage("Kayıt durumu belirtilmelidir.");
        }
    }
}
