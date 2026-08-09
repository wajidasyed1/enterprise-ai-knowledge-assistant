using KnowledgeAssistant.Domain.Documents;

namespace KnowledgeAssistant.Application.Documents;

public sealed class DocumentService
{
    private readonly IDocumentRepository _documentRepository;
    private readonly IFileStorageService _fileStorageService;
    private readonly IReadOnlyCollection<IDocumentTextExtractor> _textExtractors;
    private readonly IDocumentChunkRepository _documentChunkRepository;
    private readonly ITextChunker _textChunker;

    public DocumentService(
    IDocumentRepository documentRepository,
    IDocumentChunkRepository documentChunkRepository,
    IFileStorageService fileStorageService,
    IEnumerable<IDocumentTextExtractor> textExtractors,
    ITextChunker textChunker)
    {
        _documentRepository = documentRepository;
        _documentChunkRepository = documentChunkRepository;
        _fileStorageService = fileStorageService;
        _textExtractors = textExtractors.ToArray();
        _textChunker = textChunker;
    }

    public async Task<Document> UploadAsync(
    Stream fileStream,
    string fileName,
    string contentType,
    long fileSizeBytes,
    string uploadedBy,
    CancellationToken cancellationToken = default)
    {
        var document = new Document(
            fileName,
            contentType,
            fileSizeBytes,
            uploadedBy);

        var storagePath = await _fileStorageService.SaveAsync(
            fileStream,
            fileName,
            cancellationToken);

        document.SetStoragePath(storagePath);
        document.MarkAsProcessing();

        await _documentRepository.AddAsync(
            document,
            cancellationToken);

        try
        {
            var extractor = _textExtractors.FirstOrDefault(
                item => item.CanProcess(contentType, fileName));

            if (extractor is null)
            {
                throw new NotSupportedException(
                    $"No text extractor is available for '{fileName}'.");
            }

            await using var storedFileStream =
                await _fileStorageService.OpenReadAsync(
                    storagePath,
                    cancellationToken);

            var extractedText =
                await extractor.ExtractTextAsync(
                    storedFileStream,
                    cancellationToken);

            document.MarkTextAsExtracted(extractedText);

            var chunkContents =
    _textChunker.Chunk(
        extractedText,
        chunkSize: 1000,
        overlap: 150);

            var documentChunks =
                chunkContents
                    .Select((content, index) =>
                        new DocumentChunk(
                            document.Id,
                            index,
                            content))
                    .ToArray();

            if (documentChunks.Length > 0)
            {
                await _documentChunkRepository.AddRangeAsync(
                    documentChunks,
                    cancellationToken);
            }


            await _documentRepository.UpdateAsync(
                document,
                cancellationToken);

            return document;
        }
        catch (Exception exception)
        {
            document.MarkAsFailed(exception.Message);

            await _documentRepository.UpdateAsync(
                document,
                cancellationToken);

            throw;
        }
    }

    public async Task<Document> CreateAsync(
        CreateDocumentRequest request,
        CancellationToken cancellationToken = default)
    {
        var document = new Document(
            request.FileName,
            request.ContentType,
            request.FileSizeBytes,
            request.UploadedBy);

        await _documentRepository.AddAsync(
            document,
            cancellationToken);

        return document;
    }

    public Task<IReadOnlyList<Document>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return _documentRepository.GetAllAsync(
            cancellationToken);
    }

    public Task<Document?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return _documentRepository.GetByIdAsync(
            id,
            cancellationToken);
    }
}