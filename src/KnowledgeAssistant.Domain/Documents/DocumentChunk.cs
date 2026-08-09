namespace KnowledgeAssistant.Domain.Documents;

public sealed class DocumentChunk
{
    private DocumentChunk()
    {
    }

    public DocumentChunk(
        Guid documentId,
        int chunkIndex,
        string content)
    {
        if (documentId == Guid.Empty)
        {
            throw new ArgumentException(
                "Document id is required.",
                nameof(documentId));
        }

        if (chunkIndex < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(chunkIndex));
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            throw new ArgumentException(
                "Chunk content is required.",
                nameof(content));
        }

        Id = Guid.NewGuid();
        DocumentId = documentId;
        ChunkIndex = chunkIndex;
        Content = content.Trim();
        CreatedAtUtc = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }

    public Guid DocumentId { get; private set; }

    public int ChunkIndex { get; private set; }

    public string Content { get; private set; } = string.Empty;

    public DateTime CreatedAtUtc { get; private set; }
}