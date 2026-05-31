namespace SalesERP.UI.ViewModel.Forms
{
    public class ImageUploadViewModel
    {
        public string? ExistingImageUrl { get; set; }
        public string LabelText { get; set; } = "Profil Fotoğrafı / Ürün Resmi";

        // Yardımcı bir property: Resmin var olup olmadığını View tarafında kolayca kontrol etmek için
        public bool HasExistingImage => !string.IsNullOrWhiteSpace(ExistingImageUrl);
    }
}
