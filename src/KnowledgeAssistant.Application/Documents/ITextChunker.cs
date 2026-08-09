namespace KnowledgeAssistant.Application.Documents;

public interface ITextChunker
{
    IReadOnlyList<string> Chunk(
        string text,
        int chunkSize = 1000,
        int overlap = 150);
}