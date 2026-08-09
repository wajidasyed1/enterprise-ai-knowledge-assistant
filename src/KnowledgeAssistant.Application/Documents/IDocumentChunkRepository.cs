using KnowledgeAssistant.Domain.Documents;

namespace KnowledgeAssistant.Application.Documents;

public interface IDocumentChunkRepository
{
    Task AddRangeAsync(
        IReadOnlyCollection<DocumentChunk> chunks,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DocumentChunk>> GetByDocumentIdAsync(
        Guid documentId,
        CancellationToken cancellationToken = default);
}