namespace SalesERP.UI.Services.Interfaces.Infrastructure
{
    public interface IFileService
    {
        Task<string?> UploadAsync(IFormFile file, string folderName);
        Task<string?> UpdateAsync(IFormFile? newFile, string? oldFilePath, string folderName);
        void Delete(string? filePath);
    }
}
