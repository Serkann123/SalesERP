using SalesERP.Shared.Validators.ProductEntry;
using SalesERP.UI.Dtos.ProductEntryDto;

namespace SalesERP.UI.Validators.ProductEntryValidator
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
        }
    }
}