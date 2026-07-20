namespace SalesERP.UI.ViewModels.Common
{
    public class FileUploadOptions
    {
        public string RootPath { get; set; }
        public string UserImagePath { get; set; }
        public string ProductImagePath { get; set; }
        public List<string> AllowedExtensions { get; set; }
        public int MaxFileSizeMB { get; set; }
    }
}
