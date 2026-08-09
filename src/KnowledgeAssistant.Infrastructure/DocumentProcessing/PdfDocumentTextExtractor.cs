using System.Text;
using KnowledgeAssistant.Application.Documents;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace KnowledgeAssistant.Infrastructure.DocumentProcessing;

public sealed class PdfDocumentTextExtractor : IDocumentTextExtractor
{
    public bool CanProcess(
        string contentType,
        string fileName)
    {
        var extension = Path.GetExtension(fileName);

        return string.Equals(
                   extension,
                   ".pdf",
                   StringComparison.OrdinalIgnoreCase)
               || string.Equals(
                   contentType,
                   "application/pdf",
                   StringComparison.OrdinalIgnoreCase);
    }

    public Task<string> ExtractTextAsync(
        Stream fileStream,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(fileStream);

        cancellationToken.ThrowIfCancellationRequested();

        using var pdfDocument = PdfDocument.Open(fileStream);

        var textBuilder = new StringBuilder();

        foreach (var page in pdfDocument.GetPages())
        {
            cancellationToken.ThrowIfCancellationRequested();

            var pageText =
                ContentOrderTextExtractor.GetText(page);

            textBuilder.AppendLine(pageText);
            textBuilder.AppendLine();
        }

        return Task.FromResult(
            textBuilder.ToString().Trim());
    }
}