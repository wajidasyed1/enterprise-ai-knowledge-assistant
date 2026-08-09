using KnowledgeAssistant.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using KnowledgeAssistant.Application.Documents;
using KnowledgeAssistant.Infrastructure.Repositories;
using KnowledgeAssistant.Infrastructure.Storage;
using KnowledgeAssistant.Infrastructure.DocumentProcessing;
using KnowledgeAssistant.Infrastructure.TextProcessing;

namespace KnowledgeAssistant.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string 'DefaultConnection' was not found.");

        services.AddDbContext<KnowledgeAssistantDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IDocumentRepository, DocumentRepository>();
        services.AddScoped<IFileStorageService, LocalFileStorageService>();
        services.AddScoped<IDocumentTextExtractor, PdfDocumentTextExtractor>();
        services.AddScoped<ITextChunker, SlidingWindowTextChunker>();
        services.AddScoped<IDocumentChunkRepository, DocumentChunkRepository>();

        return services;
    }
}