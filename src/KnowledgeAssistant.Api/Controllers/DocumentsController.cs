using KnowledgeAssistant.Application.Documents;
using KnowledgeAssistant.Api.Models.Documents;
using Microsoft.AspNetCore.Mvc;

namespace KnowledgeAssistant.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class DocumentsController : ControllerBase
{
    private readonly DocumentService _documentService;

    public DocumentsController(
        DocumentService documentService)
    {
        _documentService = documentService;
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateDocumentRequest request,
        CancellationToken cancellationToken)
    {
        var document = await _documentService.CreateAsync(
            request,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = document.Id },
            document);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
    {
        var documents =
            await _documentService.GetAllAsync(
                cancellationToken);

        return Ok(documents);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var document =
            await _documentService.GetByIdAsync(
                id,
                cancellationToken);

        if (document is null)
        {
            return NotFound();
        }

        return Ok(document);
    }

    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Upload(
    [FromForm] UploadDocumentRequest request,
    CancellationToken cancellationToken)
    {
        if (request.File.Length == 0)
        {
            return BadRequest("The uploaded file is empty.");
        }

        var allowedExtensions = new[]
        {
        ".pdf",
        ".docx",
        ".txt"
    };

        var extension =
            Path.GetExtension(request.File.FileName).ToLowerInvariant();

        if (!allowedExtensions.Contains(extension))
        {
            return BadRequest(
                "Only PDF, DOCX, and TXT files are supported.");
        }

        const long maximumFileSize = 10 * 1024 * 1024;

        if (request.File.Length > maximumFileSize)
        {
            return BadRequest(
                "The maximum supported file size is 10 MB.");
        }

        await using var stream =
            request.File.OpenReadStream();

        var document = await _documentService.UploadAsync(
            stream,
            request.File.FileName,
            request.File.ContentType,
            request.File.Length,
            request.UploadedBy,
            cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = document.Id },
            document);
    }
}