using KnowledgeAssistant.Application.Documents;
using KnowledgeAssistant.Domain.Documents;
using KnowledgeAssistant.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KnowledgeAssistant.Infrastructure.Repositories;

public sealed class DocumentRepository : IDocumentRepository
{
    private readonly KnowledgeAssistantDbContext _dbContext;

    public DocumentRepository(
        KnowledgeAssistantDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(
        Document document,
        CancellationToken cancellationToken = default)
    {
        await _dbContext.Documents.AddAsync(
            document,
            cancellationToken);

        await _dbContext.SaveChangesAsync(
            cancellationToken);
    }

    public async Task<IReadOnlyList<Document>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Documents
            .AsNoTracking()
            .OrderByDescending(document => document.UploadedAtUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<Document?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Documents
            .AsNoTracking()
            .FirstOrDefaultAsync(
                document => document.Id == id,
                cancellationToken);
    }
    public async Task UpdateAsync(
    Document document,
    CancellationToken cancellationToken = default)
    {
        _dbContext.Documents.Update(document);

        await _dbContext.SaveChangesAsync(
            cancellationToken);
    }
}