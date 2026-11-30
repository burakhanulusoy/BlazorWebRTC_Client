using Microsoft.AspNetCore.Http;

namespace BlazorWebRTC_Application.Services.FileServices;

public class FileService : IFileService
{
    public async Task<string> SaveAsync(IFormFile file, string folderName, CancellationToken cancellationToken)
    {
        var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", folderName);
        Directory.CreateDirectory(folder);

        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
        var filePath = Path.Combine(folder, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream, cancellationToken);

        return $"/{folderName}/{fileName}";
    }
}
