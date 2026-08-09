using KnowledgeAssistant.Application.Documents;

namespace KnowledgeAssistant.Infrastructure.TextProcessing;

public sealed class SlidingWindowTextChunker : ITextChunker
{
    public IReadOnlyList<string> Chunk(
        string text,
        int chunkSize = 1000,
        int overlap = 150)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return Array.Empty<string>();
        }

        if (chunkSize <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(chunkSize),
                "Chunk size must be greater than zero.");
        }

        if (overlap < 0 || overlap >= chunkSize)
        {
            throw new ArgumentOutOfRangeException(
                nameof(overlap),
                "Overlap must be zero or greater and smaller than the chunk size.");
        }

        var chunks = new List<string>();

        var start = 0;

        while (start < text.Length)
        {
            var length =
                Math.Min(chunkSize, text.Length - start);

            var chunk =
                text.Substring(start, length).Trim();

            if (!string.IsNullOrWhiteSpace(chunk))
            {
                chunks.Add(chunk);
            }

            if (start + length >= text.Length)
            {
                break;
            }

            start += chunkSize - overlap;
        }

        return chunks;
    }
}