using LegalFlow.Infrastructure.AI.Results;
using Microsoft.AspNetCore.Hosting;

namespace LegalFlow.Infrastructure.AI.UploadFile;

public sealed class LocalFileStorageService : IFileStorage
{
    private readonly IWebHostEnvironment _environment;

    public LocalFileStorageService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<StoredFileResult> SaveAsync(
        Stream stream, string originalFileName, string contentType, string userId,
       string role, string categoryStorageFolder)
    {
        var extension = Path.GetExtension(originalFileName);

        var storedFileName = $"{Guid.NewGuid()}{extension}";

        string rootFolder = role == "Admin"
            ? "Admin"
            : role == "Client" ?
                Path.Combine("Client", userId.ToString())
                : Path.Combine("Lawyer", userId.ToString());

        var folder = Path.Combine(
            _environment.WebRootPath,
            "uploads",
            rootFolder,
            categoryStorageFolder,
            DateTime.UtcNow.Year.ToString(),
            DateTime.UtcNow.Month.ToString("00"));

        Directory.CreateDirectory(folder);

        var fullPath = Path.Combine(folder, storedFileName);

        await using var output = new FileStream(
            fullPath,
            FileMode.Create,
            FileAccess.Write,
            FileShare.None);

        await stream.CopyToAsync(output);

        var relativePath = Path.Combine(
             _environment.WebRootPath,
            "uploads",
            rootFolder,
            categoryStorageFolder,
            DateTime.UtcNow.Year.ToString(),
            DateTime.UtcNow.Month.ToString("00"),
            storedFileName)
            .Replace("\\", "/");

        return new StoredFileResult
        {
            FileName = originalFileName,
            FilePath = relativePath,
            ContentType = contentType,
            FileSize = stream.Length
        };
    }

    public Task<Stream> OpenReadAsync(string filePath)
    {
        var fullPath = Path.Combine(
            _environment.WebRootPath,
            filePath.Replace("/", Path.DirectorySeparatorChar.ToString()));

        if (!File.Exists(fullPath))
            throw new FileNotFoundException($"File not found: {filePath}");

        Stream stream = new FileStream(
            fullPath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read);

        return Task.FromResult(stream);
    }

    public Task DeleteAsync(string filePath)
    {
        var fullPath = Path.Combine(
            _environment.WebRootPath,
            filePath.Replace("/", Path.DirectorySeparatorChar.ToString()));

        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        return Task.CompletedTask;
    }

    public Task<bool> ExistsAsync(string filePath)
    {
        var fullPath = Path.Combine(
            _environment.WebRootPath,
            filePath.Replace("/", Path.DirectorySeparatorChar.ToString()));

        return Task.FromResult(File.Exists(fullPath));
    }

}