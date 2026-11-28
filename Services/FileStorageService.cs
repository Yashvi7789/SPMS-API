using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using SPMSAPI.IServices;

namespace SPMSAPI.Services
{
    public sealed class FileStorageService : IFileStorageService
    {
        private static readonly HashSet<string> AllowedExtensions =
            new(StringComparer.OrdinalIgnoreCase)
            {
                ".jpg", ".jpeg", ".png", ".webp", ".gif"
            };

        private const long MaxFileSize = 5 * 1024 * 1024;
        private readonly IWebHostEnvironment _environment;

        public FileStorageService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string> SaveProfilePictureAsync(IFormFile file)
        {
            try
            {
                if (file == null || file.Length == 0)
                    throw new ArgumentException("Please select a file.");

                if (file.Length > MaxFileSize)
                    throw new ArgumentException("Profile picture must be 5 MB or smaller.");

                var extension = Path.GetExtension(file.FileName);
                if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.Contains(extension))
                    throw new ArgumentException("Only JPG, JPEG, PNG, WEBP and GIF files are allowed.");

                var root = _environment.WebRootPath;
                if (string.IsNullOrWhiteSpace(root))
                    root = Path.Combine(_environment.ContentRootPath, "wwwroot");

                var uploadDirectory = Path.Combine(root, "uploads", "profile");
                Directory.CreateDirectory(uploadDirectory);

                var safeFileName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
                var fullPath = Path.Combine(uploadDirectory, safeFileName);

                await using var stream = new FileStream(
                    fullPath,
                    FileMode.CreateNew,
                    FileAccess.Write,
                    FileShare.None,
                    81920,
                    useAsync: true
                );

                await file.CopyToAsync(stream);
                return $"/uploads/profile/{safeFileName}";
            }
            catch
            {
                throw;
            }
        }

        public Task DeleteProfilePictureAsync(string? relativePath)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(relativePath))
                    return Task.CompletedTask;

                var normalized = relativePath.Replace('\\', '/');
                const string prefix = "/uploads/profile/";

                if (!normalized.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                    return Task.CompletedTask;

                var root = _environment.WebRootPath;
                if (string.IsNullOrWhiteSpace(root))
                    root = Path.Combine(_environment.ContentRootPath, "wwwroot");

                var fileName = Path.GetFileName(normalized);
                if (string.IsNullOrWhiteSpace(fileName))
                    return Task.CompletedTask;

                var fullPath = Path.Combine(root, "uploads", "profile", fileName);
                if (File.Exists(fullPath))
                    File.Delete(fullPath);

                return Task.CompletedTask;
            }
            catch
            {
                // A stale old file must never make a successful profile update fail.
                return Task.CompletedTask;
            }
        }
    }
}
