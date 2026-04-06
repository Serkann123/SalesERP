using FluentValidation;
using SalesERP.DTO.ProductEntryDto;

namespace SalesERP.Business.Validators.ProductEntryValidators
{
    public class CreateProductEntryValidator : AbstractValidator<CreateProductEntryDto>
    {
        public CreateProductEntryValidator()
        {
            RuleFor(x => x.ProductId)
                .GreaterThan(0).WithMessage("Girişi yapılacak geçerli bir ürün seçilmelidir.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("Giriş miktarı en az 1 olmalıdır.");

            RuleFor(x => x.EntryDate)
                .NotEmpty().WithMessage("Giriş tarihi boş geçilemez.");

            RuleFor(x => x.PurchasePrice)
                .GreaterThan(0).WithMessage("Alış fiyatı 0'dan büyük olmalıdır.");

            RuleFor(x => x.SupplierName)
                .NotEmpty().WithMessage("Tedarikçi adı belirtilmelidir.")
                .MaximumLength(200).WithMessage("Tedarikçi adı en fazla 200 karakter olabilir.");

            RuleFor(x => x.Status)
                .NotNull().WithMessage("Durum bilgisi belirtilmelidir.");
        }
    }
}
