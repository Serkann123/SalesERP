using FluentValidation;
using SalesERP.DTO.ProductEntryDto;
using SalesERP.Shared.Validators.ProductEntry;

namespace SalesERP.Business.Validators.ProductEntryValidators
{
    public class UpdateProductEntryValidator : ProductEntryValidatorBase<UpdateProductEntryDto>
    {
        public UpdateProductEntryValidator()
        {
            AddIdRule(x => x.ProductEntryId);

            AddCommonRules(
                x => x.ProductId,
                x => x.Quantity,
                x => x.EntryDate,
                x => x.PurchasePrice,
                x => x.SupplierName
            );

            RuleFor(x => x.Status)
                    .NotNull().WithMessage("Kayıt durumu belirtilmelidir.");
        }
    }
}
