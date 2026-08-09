namespace KnowledgeAssistant.Domain.Documents;

public enum DocumentStatus
{
    Uploaded = 1,
    Processing = 2,
    TextExtracted = 3,
    Indexed = 4,
    Failed = 5
}