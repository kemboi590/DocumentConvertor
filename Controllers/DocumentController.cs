using Document_Converter.Interfaces;
using Document_Converter.Models;
using Microsoft.AspNetCore.Mvc;

namespace Document_Converter.Controllers;

/// <summary>
/// API controller for document conversion operations.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class DocumentController : ControllerBase
{
    private readonly IDocumentConverterService _converterService;
    private readonly ILogger<DocumentController> _logger;

    public DocumentController(
        IDocumentConverterService converterService,
        ILogger<DocumentController> logger)
    {
        _converterService = converterService;
        _logger = logger;
    }

    /// <summary>
    /// Converts a Word document to PDF.
    /// </summary>
    /// <param name="file">The Word document file (.docx or .doc).</param>
    /// <returns>The converted PDF file.</returns>
    [HttpPost("convert")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [DisableRequestSizeLimit]
    public async Task<IActionResult> ConvertDocument([FromForm] IFormFile? file)
    {
        // Debug: Log what we're receiving
        _logger.LogInformation("Request ContentType: {ContentType}", Request.ContentType);
        _logger.LogInformation("Form files count: {Count}", Request.Form.Files.Count);

        foreach (var f in Request.Form.Files)
        {
            _logger.LogInformation("Found file - Name: {Name}, FileName: {FileName}, Length: {Length}",
                f.Name, f.FileName, f.Length);
        }

        // Try to get file from Request.Form.Files if parameter binding failed
        if (file == null || file.Length == 0)
        {
            file = Request.Form.Files.FirstOrDefault();
        }

        if (file == null || file.Length == 0)
        {
            _logger.LogWarning("Convert request received with no file");
            return BadRequest(new ProblemDetails
            {
                Title = "No file uploaded",
                Detail = "Please upload a valid Word document (.docx or .doc).",
                Status = StatusCodes.Status400BadRequest
            });
        }

        _logger.LogInformation("Received conversion request for file: {FileName}, Size: {Size} bytes",
            file.FileName, file.Length);

        var request = new ConversionRequest
        {
            File = file,
            SourceFormat = Path.GetExtension(file.FileName)?.TrimStart('.').ToLowerInvariant() ?? "docx",
            TargetFormat = "pdf"
        };

        var result = await _converterService.ConvertAsync(request);

        if (!result.Success)
        {
            _logger.LogWarning("Conversion failed: {Error}", result.ErrorMessage);
            return BadRequest(new ProblemDetails
            {
                Title = "Conversion failed",
                Detail = result.ErrorMessage,
                Status = StatusCodes.Status400BadRequest
            });
        }

        _logger.LogInformation("Conversion successful, returning file: {FileName}", result.FileName);

        return File(result.ConvertedFile!, result.ContentType, result.FileName);
    }

    /// <summary>
    /// Converts a PDF document to Word format.
    /// </summary>
    /// <param name="file">The PDF document file (.pdf).</param>
    /// <param name="targetFormat">Target format: "docx" (default) or "doc".</param>
    /// <returns>The converted Word file.</returns>
    [HttpPost("convert/pdf-to-word")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    [DisableRequestSizeLimit]
    public async Task<IActionResult> ConvertPdfToWord(
        [FromForm] IFormFile? file,
        [FromForm] string targetFormat = "docx")
    {
        _logger.LogInformation("PDF to Word conversion request received. targetFormat parameter: '{TargetFormat}'", targetFormat);

        // Log all form fields for debugging
        foreach (var key in Request.Form.Keys)
        {
            _logger.LogInformation("Form field: {Key} = {Value}", key, Request.Form[key]);
        }

        // Try to get file from Request.Form.Files if parameter binding failed
        if (file == null || file.Length == 0)
        {
            file = Request.Form.Files.FirstOrDefault();
        }

        if (file == null || file.Length == 0)
        {
            _logger.LogWarning("Convert request received with no file");
            return BadRequest(new ProblemDetails
            {
                Title = "No file uploaded",
                Detail = "Please upload a valid PDF document (.pdf).",
                Status = StatusCodes.Status400BadRequest
            });
        }

        // Validate file extension
        var extension = Path.GetExtension(file.FileName)?.TrimStart('.').ToLowerInvariant();
        if (extension != "pdf")
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid file type",
                Detail = "This endpoint only accepts PDF files. Please upload a .pdf file.",
                Status = StatusCodes.Status400BadRequest
            });
        }

        // Validate target format
        targetFormat = targetFormat.ToLowerInvariant();
        if (targetFormat != "docx" && targetFormat != "doc")
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid target format",
                Detail = "Target format must be 'docx' or 'doc'.",
                Status = StatusCodes.Status400BadRequest
            });
        }

        _logger.LogInformation("Received PDF to Word conversion request for file: {FileName}, Size: {Size} bytes, Target: {Target}",
            file.FileName, file.Length, targetFormat);

        var request = new ConversionRequest
        {
            File = file,
            SourceFormat = "pdf",
            TargetFormat = targetFormat
        };

        var result = await _converterService.ConvertAsync(request);

        if (!result.Success)
        {
            _logger.LogWarning("PDF to Word conversion failed: {Error}", result.ErrorMessage);
            return BadRequest(new ProblemDetails
            {
                Title = "Conversion failed",
                Detail = result.ErrorMessage,
                Status = StatusCodes.Status400BadRequest
            });
        }

        _logger.LogInformation("PDF to Word conversion successful, returning file: {FileName}", result.FileName);

        return File(result.ConvertedFile!, result.ContentType, result.FileName);
    }

    /// <summary>
    /// Gets the list of supported conversion formats.
    /// </summary>
    /// <returns>Lists of supported source and target formats.</returns>
    [HttpGet("formats")]
    [ProducesResponseType(typeof(SupportedFormatsResponse), StatusCodes.Status200OK)]
    public IActionResult GetSupportedFormats()
    {
        return Ok(new SupportedFormatsResponse
        {
            SourceFormats = _converterService.SupportedSourceFormats.ToList(),
            TargetFormats = _converterService.SupportedTargetFormats.ToList()
        });
    }
}

/// <summary>
/// Response model for supported formats endpoint.
/// </summary>
public class SupportedFormatsResponse
{
    public List<string> SourceFormats { get; set; } = new();
    public List<string> TargetFormats { get; set; } = new();
}
