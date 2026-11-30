using Microsoft.AspNetCore.Http;

namespace BlazorWebRTC_Application.Services.FileServices
{
    public interface IFileService
    {
        Task<string> SaveAsync(IFormFile file, string folderName, CancellationToken cancellationToken);
    }
}
