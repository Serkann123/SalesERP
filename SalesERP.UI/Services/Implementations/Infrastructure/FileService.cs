using Microsoft.Extensions.Options;
using SalesERP.UI.Services.Interfaces.Infrastructure;
using SalesERP.UI.ViewModels.Common;

namespace SalesERP.UI.Services.Implementations.Infrastructure;

public class FileService : IFileService
{
    private readonly IWebHostEnvironment _env;
    private readonly FileUploadOptions _options;

    public FileService(
        IWebHostEnvironment env,
        IOptions<FileUploadOptions> options)
    {
        _env = env;
        _options = options.Value;
    }

    public async Task<string?> UploadAsync(
        IFormFile file,
        string folderName)
    {
        if (file is null || file.Length == 0)
            return null;

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        if (!_options.AllowedExtensions.Contains(
                extension,
                StringComparer.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "Geçersiz dosya formatı.",
                nameof(file));
        }

        var maxSize = _options.MaxFileSizeMB * 1024L * 1024L;

        if (file.Length > maxSize)
        {
            throw new ArgumentException(
                $"Dosya boyutu en fazla {_options.MaxFileSizeMB} MB olabilir.",
                nameof(file));
        }

        if (!await HasValidImageSignatureAsync(file, extension))
        {
            throw new ArgumentException(
                "Dosyanın içeriği geçerli bir görsel değil.",
                nameof(file));
        }

        var uploadRoot = GetUploadRoot();
        var folderPath = GetContainedPath(uploadRoot, folderName);

        Directory.CreateDirectory(folderPath);

        var fileName = $"{Guid.NewGuid():N}{extension}";
        var fullPath = Path.Combine(folderPath, fileName);

        await using var stream = new FileStream(
            fullPath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None);

        await file.CopyToAsync(stream);

        var rootPath = _options.RootPath.Trim('/', '\\');
        var targetFolder = folderName.Trim('/', '\\');

        return $"/{rootPath}/{targetFolder}/{fileName}";
    }

    public void Delete(string? filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            return;

        var uploadRoot = GetUploadRoot();

        var relativePath = filePath
            .TrimStart('/', '\\')
            .Replace('/', Path.DirectorySeparatorChar);

        var configuredRoot = _options.RootPath
            .Trim('/', '\\')
            .Replace('/', Path.DirectorySeparatorChar);

        if (relativePath.StartsWith(
                configuredRoot + Path.DirectorySeparatorChar,
                StringComparison.OrdinalIgnoreCase))
        {
            relativePath = relativePath[(configuredRoot.Length + 1)..];
        }

        var fullPath = GetContainedPath(uploadRoot, relativePath);

        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }

    public async Task<string?> UpdateAsync(
        IFormFile? newFile,
        string? oldFilePath,
        string folderName)
    {
        if (newFile is null || newFile.Length == 0)
            return oldFilePath;

        var newPath = await UploadAsync(newFile, folderName);

        Delete(oldFilePath);

        return newPath;
    }

    private string GetUploadRoot()
    {
        var webRoot = _env.WebRootPath
            ?? throw new InvalidOperationException(
                "Web kök dizini bulunamadı.");

        return Path.GetFullPath(
            Path.Combine(webRoot, _options.RootPath));
    }

    private static string GetContainedPath(
        string rootPath,
        string relativePath)
    {
        var fullPath = Path.GetFullPath(
            Path.Combine(rootPath, relativePath));

        var rootWithSeparator = rootPath.TrimEnd(
            Path.DirectorySeparatorChar,
            Path.AltDirectorySeparatorChar)
            + Path.DirectorySeparatorChar;

        if (!fullPath.StartsWith(
                rootWithSeparator,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "Geçersiz dosya yolu.",
                nameof(relativePath));
        }

        return fullPath;
    }

    private static async Task<bool> HasValidImageSignatureAsync(
        IFormFile file,
        string extension)
    {
        var header = new byte[12];

        await using var stream = file.OpenReadStream();

        var bytesRead = await stream.ReadAsync(
            header.AsMemory(0, header.Length));

        return extension switch
        {
            ".jpg" or ".jpeg" =>
                bytesRead >= 3 &&
                header[0] == 0xFF &&
                header[1] == 0xD8 &&
                header[2] == 0xFF,

            ".png" =>
                bytesRead >= 8 &&
                header.AsSpan(0, 8).SequenceEqual(
                    new byte[]
                    {
                        0x89, 0x50, 0x4E, 0x47,
                        0x0D, 0x0A, 0x1A, 0x0A
                    }),

            ".webp" =>
                bytesRead >= 12 &&
                header.AsSpan(0, 4).SequenceEqual("RIFF"u8) &&
                header.AsSpan(8, 4).SequenceEqual("WEBP"u8),

            _ => false
        };
    }
}