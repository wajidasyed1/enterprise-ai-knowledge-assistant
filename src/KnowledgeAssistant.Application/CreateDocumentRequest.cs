namespace KnowledgeAssistant.Application.Documents;

public sealed record CreateDocumentRequest(
    string FileName,
    string ContentType,
    long FileSizeBytes,
    string UploadedBy);