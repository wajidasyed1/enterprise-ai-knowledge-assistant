using KnowledgeAssistant.Domain.Documents;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KnowledgeAssistant.Infrastructure.Persistence.Configurations;

public sealed class DocumentChunkConfiguration
    : IEntityTypeConfiguration<DocumentChunk>
{
    public void Configure(
        EntityTypeBuilder<DocumentChunk> builder)
    {
        builder.ToTable("DocumentChunks");

        builder.HasKey(chunk => chunk.Id);

        builder.Property(chunk => chunk.DocumentId)
            .IsRequired();

        builder.Property(chunk => chunk.ChunkIndex)
            .IsRequired();

        builder.Property(chunk => chunk.Content)
            .HasColumnType("nvarchar(max)")
            .IsRequired();

        builder.Property(chunk => chunk.CreatedAtUtc)
            .IsRequired();

        builder.HasIndex(chunk =>
            new
            {
                chunk.DocumentId,
                chunk.ChunkIndex
            })
            .IsUnique();
    }
}