using FluentValidation;
using SalesERP.DTO.StockMovementDto;

namespace SalesERP.Business.Validators.StockMovementValidators
{
    public class CreateStockMovementValidator : AbstractValidator<CreateStockMovementDto>
    {
        public CreateStockMovementValidator()
        {
            RuleFor(x => x.ProductId)
                .GreaterThan(0).WithMessage("Hangi ürünün hareket göreceği belirtilmelidir.");

            RuleFor(x => x.MovementType)
                .NotEmpty().WithMessage("Hareket türü boş geçilemez.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("Miktar 0'dan büyük olmalıdır.");

            RuleFor(x => x.Date)
                .NotEmpty().WithMessage("Hareket tarihi boş geçilemez.");

            RuleFor(x => x.Description)
                .MaximumLength(250).WithMessage("Açıklama en fazla 250 karakter olabilir.");

            RuleFor(x => x.Status)
                .NotNull().WithMessage("Kayıt durumu belirtilmelidir.");
        }
    }
}
