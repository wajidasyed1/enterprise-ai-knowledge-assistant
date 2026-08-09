using KnowledgeAssistant.Application.Documents;
using KnowledgeAssistant.Domain.Documents;
using KnowledgeAssistant.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KnowledgeAssistant.Infrastructure.Repositories;

public sealed class DocumentChunkRepository
    : IDocumentChunkRepository
{
    private readonly KnowledgeAssistantDbContext _dbContext;

    public DocumentChunkRepository(
        KnowledgeAssistantDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddRangeAsync(
        IReadOnlyCollection<DocumentChunk> chunks,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.DocumentChunks.AddRangeAsync(
            chunks,
            cancellationToken);

        await _dbContext.SaveChangesAsync(
            cancellationToken);
    }

    public async Task<IReadOnlyList<DocumentChunk>>
        GetByDocumentIdAsync(
            Guid documentId,
            CancellationToken cancellationToken = default)
    {
        return await _dbContext.DocumentChunks
            .AsNoTracking()
            .Where(chunk =>
                chunk.DocumentId == documentId)
            .OrderBy(chunk => chunk.ChunkIndex)
            .ToListAsync(cancellationToken);
    }
}