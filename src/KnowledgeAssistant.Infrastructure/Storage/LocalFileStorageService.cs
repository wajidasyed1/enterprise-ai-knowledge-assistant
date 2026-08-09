using KnowledgeAssistant.Application.Documents;

namespace KnowledgeAssistant.Infrastructure.Storage;

public sealed class LocalFileStorageService : IFileStorageService
{
    private readonly string _uploadDirectory;

    public LocalFileStorageService()
    {
        _uploadDirectory = Path.Combine(
            Directory.GetCurrentDirectory(),
            "uploads");

        Directory.CreateDirectory(_uploadDirectory);
    }

    public async Task<string> SaveAsync(
        Stream fileStream,
        string fileName,
        CancellationToken cancellationToken = default)
    {
        var safeFileName = Path.GetFileName(fileName);

        var storedFileName =
            $"{Guid.NewGuid():N}_{safeFileName}";

        var fullPath = Path.Combine(
            _uploadDirectory,
            storedFileName);

        await using var outputStream = new FileStream(
            fullPath,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 81920,
            useAsync: true);

        await fileStream.CopyToAsync(
            outputStream,
            cancellationToken);

        return fullPath;
    }
    public Task<Stream> OpenReadAsync(
    string storagePath,
    CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (!File.Exists(storagePath))
        {
            throw new FileNotFoundException(
                "The stored document could not be found.",
                storagePath);
        }

        Stream stream = new FileStream(
            storagePath,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            bufferSize: 81920,
            useAsync: true);

        return Task.FromResult(stream);
    }
}