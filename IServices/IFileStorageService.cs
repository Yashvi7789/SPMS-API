using Microsoft.AspNetCore.Http;

namespace SPMSAPI.IServices
{
    public interface IFileStorageService
    {
        Task<string> SaveProfilePictureAsync(IFormFile file);
        Task DeleteProfilePictureAsync(string? relativePath);
    }
}
