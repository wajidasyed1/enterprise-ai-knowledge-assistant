using KnowledgeAssistant.Infrastructure.TextProcessing;

namespace KnowledgeAssistant.UnitTests.TextProcessing;

public sealed class SlidingWindowTextChunkerTests
{
    private readonly SlidingWindowTextChunker _chunker = new();

    [Fact]
    public void Chunk_returns_single_chunk_for_short_text()
    {
        var text = "This is a short document.";

        var chunks = _chunker.Chunk(
            text,
            chunkSize: 100,
            overlap: 10);

        Assert.Single(chunks);
        Assert.Equal(text, chunks[0]);
    }

    [Fact]
    public void Chunk_splits_long_text()
    {
        var text = new string('A', 2500);

        var chunks = _chunker.Chunk(
            text,
            chunkSize: 1000,
            overlap: 100);

        Assert.True(chunks.Count > 1);
    }

    [Fact]
    public void Chunk_returns_empty_for_blank_text()
    {
        var chunks = _chunker.Chunk("");

        Assert.Empty(chunks);
    }

    [Fact]
    public void Chunk_rejects_invalid_overlap()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            _chunker.Chunk(
                "sample",
                chunkSize: 100,
                overlap: 100));
    }
}