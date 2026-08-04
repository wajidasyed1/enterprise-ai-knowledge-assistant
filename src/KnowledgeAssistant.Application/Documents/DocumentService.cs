using KnowledgeAssistant.Domain.Documents;

namespace KnowledgeAssistant.Application.Documents;

public sealed class DocumentService
{
    private readonly IDocumentRepository _documentRepository;

    public DocumentService(
        IDocumentRepository documentRepository)
    {
        _documentRepository = documentRepository;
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