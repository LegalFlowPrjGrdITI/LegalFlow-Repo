using global::LegalFlow.Core.Features.AI.FilePipeLineFeatrure.Abstractions.Interfaces;
using global::LegalFlow.Core.Features.AI.FilePipeLineFeatrure.Commands.Responses;

using Microsoft.AspNetCore.Hosting;


namespace LegalFlow.Core.Features.AI.FilePipeLineFeatrure.Abstractions.Implementations;

public sealed class LocalFileStorageService : IFileStorageService
{
    private readonly IWebHostEnvironment _environment;

    public LocalFileStorageService(IWebHostEnvironment environment)
    {
        _environment = environment;
    }

    public async Task<StoredFileResult> SaveAsync(Stream stream, string originalFileName,
        string contentType)
    {
        var extension = Path.GetExtension(originalFileName);

        var storedFileName = $"{Guid.NewGuid()}{extension}";

        var folder = Path.Combine(
            _environment.WebRootPath,
            "uploads",
            "documents",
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
            "uploads",
            "documents",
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

    private string GetFullPath(string relativePath)
    {
        return Path.Combine(
            _environment.WebRootPath,
            relativePath.Replace("/", Path.DirectorySeparatorChar.ToString()));
    }
}