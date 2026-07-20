namespace SalesERP.UI.ViewModels.Forms;

public class ImageUploadViewModel
{
    public string? ExistingImageUrl { get; set; }
    public string LabelText { get; set; } = "Profil Fotoğrafı / Ürün Resmi";

    public bool HasExistingImage
    {
        get
        {
            if (string.IsNullOrWhiteSpace(ExistingImageUrl))
                return false;

            var value = ExistingImageUrl.Trim();

            return !value.Equals("#", StringComparison.OrdinalIgnoreCase) &&
                   !value.Equals("null", StringComparison.OrdinalIgnoreCase) &&
                   !value.Equals("undefined", StringComparison.OrdinalIgnoreCase);
        }
    }
}