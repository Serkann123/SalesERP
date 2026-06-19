using FluentValidation;
using SalesERP.Shared.Validators.Product;
using SalesERP.UI.Dtos.ProductDto;

namespace SalesERP.UI.Validators.ProductValidator
{
    public class UpdateProductValidator : ProductValidatorBase<UpdateProductDto>
    {
        public UpdateProductValidator()
        {
            AddIdRule(x => x.ProductId);

            AddCommonRules(
                x => x.Name,
                x => x.Price,
                x => x.ImageUrl,
                x => x.CategoryId,
                x => x.StockQuantity,
                x => x.Description
            );

            AddImageFileRules();
        }

        private void AddImageFileRules()
        {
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
        }
    }
}