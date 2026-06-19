using FluentValidation;
using SalesERP.DTO.ProductDto;
using SalesERP.Shared.Validators.Product;

namespace SalesERP.Business.Validators.ProductValidators
{
    public class CreateProductValidator : ProductValidatorBase<CreateProductDto>
    {
        public CreateProductValidator()
        {
            AddCommonRules(
                x => x.Name,
                x => x.Price,
                x => x.ImageUrl,
                x => x.CategoryId,
                x => x.StockQuantity,
                x => x.Description
            );

            RuleFor(x => x.Status)
                .NotNull().WithMessage("Durum bilgisi belirtilmelidir.");
        }
    }
}
