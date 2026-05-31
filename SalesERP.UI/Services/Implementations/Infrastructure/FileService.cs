using Microsoft.Extensions.Options;
using SalesERP.UI.Services.Interfaces.Infrastructure;
using SalesERP.UI.ViewModel.Comon;

namespace SalesERP.UI.Services.Implementations.Infrastructure
{
    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _env;
        private readonly FileUploadOptions _options;

        public FileService(IWebHostEnvironment env, IOptions<FileUploadOptions> options)
        {
            _env = env;
            _options = options.Value;
        }

        public async Task<string?> UploadAsync(IFormFile file, string folderName)
        {
            if (file == null || file.Length == 0)
                return null;

            var extension = Path.GetExtension(file.FileName).ToLower();
            if (!_options.AllowedExtensions.Contains(extension))
                throw new Exception("Geçersiz dosya formatı.");

            var maxSize = _options.MaxFileSizeMB * 1024 * 1024;

            if (file.Length > maxSize)
                throw new Exception($"Dosya boyutu en fazla {_options.MaxFileSizeMB} MB olabilir.");

            var fileName = $"{Guid.NewGuid()}{extension}";

            var folderPath = Path.Combine(_env.WebRootPath, _options.RootPath, folderName);

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            var fullPath = Path.Combine(folderPath, fileName);

            using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream);

            return $"/{_options.RootPath}/{folderName}/{fileName}";
        }

        public void Delete(string? filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                return;

            var fullPath = Path.Combine(
                _env.WebRootPath,
                filePath.TrimStart('/').Replace("/", Path.DirectorySeparatorChar.ToString())
            );

            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }

        public async Task<string?> UpdateAsync(IFormFile? newFile, string? oldFilePath, string folderName)
        {
            if (newFile == null || newFile.Length == 0)
            {
                return oldFilePath;
            }

            Delete(oldFilePath);
            return await UploadAsync(newFile, folderName);
        }
    }
}
