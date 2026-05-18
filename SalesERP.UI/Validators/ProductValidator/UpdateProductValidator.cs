using FluentValidation;
using SalesERP.UI.Dtos.ProductDto;

namespace SalesERP.UI.Validators.ProductValidator
{
    public class UpdateProductValidator : AbstractValidator<UpdateProductDto>
    {
        public UpdateProductValidator()
        {
            RuleFor(x => x.ProductId)
               .GreaterThan(0).WithMessage("Geçerli bir Id giriniz");

            RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Ürün adı boş olamaz.")
            .MaximumLength(150).WithMessage("Ürün adı en fazla 150 karakter olabilir.");

            RuleFor(x => x.Price)
                .GreaterThan(0).WithMessage("Fiyat 0'dan büyük olmalıdır.");

            RuleFor(x => x.ImageFile)
              .Must(file =>
              {
                  if (file == null)
                      return true;

                  var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

                  var extension = Path.GetExtension(file.FileName).ToLower();

                  return allowedExtensions.Contains(extension);
              })
              .WithMessage("Sadece .jpg, .jpeg, .png, .webp formatları desteklenir.");

            RuleFor(x => x.ImageFile)
                .Must(file =>
                {
                    if (file == null)
                        return true;

                    return file.Length <= 10 * 1024 * 1024;
                })
                .WithMessage("Dosya boyutu en fazla 10 MB olabilir.");

            RuleFor(x => x.CategoryId)
                    .GreaterThan(0).WithMessage("Kategori seçmek zorunludur.");

            RuleFor(x => x.StockQuantity)
                .GreaterThanOrEqualTo(0).WithMessage("Stok miktarı negatif olamaz.");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Açıklama boş olamaz.")
                .MaximumLength(500).WithMessage("Açıklama en fazla 500 karakter olabilir.");
        }
    }
}