using System.ComponentModel.DataAnnotations;

namespace KnowledgeAssistant.Api.Models.Documents;

public sealed class UploadDocumentRequest
{
    [Required]
    public IFormFile File { get; init; } = null!;

    [Required]
    public string UploadedBy { get; init; } = string.Empty;
}