using FluentValidation;
using SalesERP.DTO.ProductEntryDto;
using SalesERP.Shared.Validators.ProductEntry;

namespace SalesERP.Business.Validators.ProductEntryValidators
{
    public class CreateProductEntryValidator : ProductEntryValidatorBase<CreateProductEntryDto>
    {
        public CreateProductEntryValidator()
        {
            AddCommonRules(
                x => x.ProductId,
                x => x.Quantity,
                x => x.EntryDate,
                x => x.PurchasePrice,
                x => x.SupplierName
            );

            RuleFor(x => x.Status)
                    .NotNull().WithMessage("Durum bilgisi belirtilmelidir.");
        }
    }
}
