namespace KnowledgeAssistant.Application.Documents;

public interface IDocumentTextExtractor
{
    bool CanProcess(string contentType, string fileName);

    Task<string> ExtractTextAsync(
        Stream fileStream,
        CancellationToken cancellationToken = default);
}