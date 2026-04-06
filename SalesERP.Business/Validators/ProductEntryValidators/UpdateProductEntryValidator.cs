using FluentValidation;
using SalesERP.DTO.ProductEntryDto;

namespace SalesERP.Business.Validators.ProductEntryValidators
{
    public class UpdateProductEntryValidator : AbstractValidator<UpdateProductEntryDto>
    {
        public UpdateProductEntryValidator()
        {
            RuleFor(x => x.ProductEntryId)
                .NotEmpty().WithMessage("Güncellenecek giriş kaydı ID'si gereklidir.")
                .GreaterThan(0).WithMessage("Geçersiz giriş kaydı ID'si.");

            RuleFor(x => x.ProductId)
                .GreaterThan(0).WithMessage("Geçerli bir ürün ID'si belirtilmelidir.");

            RuleFor(x => x.Quantity)
                .GreaterThan(0).WithMessage("Miktar 0'dan büyük olmalıdır.");

            RuleFor(x => x.PurchasePrice)
                .GreaterThan(0).WithMessage("Alış fiyatı 0'dan büyük olmalıdır.");

            RuleFor(x => x.SupplierName)
                .NotEmpty().WithMessage("Tedarikçi adı boş bırakılamaz.");

            RuleFor(x => x.Status)
                .NotNull().WithMessage("Kayıt durumu belirtilmelidir.");
        }
    }
}
