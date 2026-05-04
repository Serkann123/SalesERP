using FluentValidation;
using SalesERP.DTO.ProductDto;

namespace SalesERP.Business.Validators.ProductValidators
{
    public class UpdateProductValidator : AbstractValidator<UpdateProductDto>
    {
        public UpdateProductValidator()
        {
            RuleFor(x => x.ProductId)
                .NotEmpty().WithMessage("Güncellenecek ürün ID'si gereklidir.")
                .GreaterThan(0).WithMessage("Geçersiz ürün ID'si.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Ürün adı boş bırakılamaz.")
                .MaximumLength(150).WithMessage("Ürün adı 150 karakteri geçemez.");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Fiyat 0'dan büyük olmalıdır.");

            RuleFor(x => x.StockQuantity)
                .GreaterThanOrEqualTo(0).WithMessage("Stok miktarı negatif olamaz.");

            RuleFor(x => x.ImageUrl)
                .NotEmpty().WithMessage("Görsel linki boş olamaz.")
                .MaximumLength(500).WithMessage("Görsel linki çok uzun.");

            RuleFor(x => x.CategoryId)
                .GreaterThan(0).WithMessage("Geçerli bir kategori ID'si belirtilmelidir.");

            RuleFor(x => x.Status)
                .NotNull().WithMessage("Durum bilgisi belirtilmelidir.");
        }
    }
}