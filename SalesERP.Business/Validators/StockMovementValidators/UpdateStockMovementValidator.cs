using FluentValidation;
using SalesERP.DTO.StockMovementDto;

namespace SalesERP.Business.Validators.StockMovementValidators
{
    public class UpdateStockMovementValidator : AbstractValidator<UpdateStockMovementDto>
    {
        public UpdateStockMovementValidator()
        {
            RuleFor(x => x.StockMovementId)
                .NotEmpty().WithMessage("Güncellenecek hareket ID'si gereklidir.")
                .GreaterThan(0).WithMessage("Geçersiz hareket ID'si.");

            RuleFor(x => x.ProductId)
                .GreaterThan(0).WithMessage("Geçerli bir ürün ID'si belirtilmelidir.");

            RuleFor(x => x.MovementType)
                .NotEmpty().WithMessage("Hareket türü belirtilmelidir.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("Miktar 0'dan büyük olmalıdır.");

            RuleFor(x => x.Status)
                .NotNull().WithMessage("Durum bilgisi belirtilmelidir.");
        }
    }
}
