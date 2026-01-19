using Document_Converter.Interfaces;
using Document_Converter.Models;
using Syncfusion.DocIO;
using Syncfusion.DocIO.DLS;
using Syncfusion.DocIORenderer;
using Syncfusion.Pdf;

namespace Document_Converter.Services;

/// <summary>
/// Service for converting documents between different formats.
/// Uses Syncfusion DocIO for high-quality Word to PDF conversion.
/// </summary>
public class DocumentConverterService : IDocumentConverterService
{
    private readonly ILogger<DocumentConverterService> _logger;

    private static readonly HashSet<string> _supportedSourceFormats = new(StringComparer.OrdinalIgnoreCase)
    {
        "docx", "doc"
    };

    private static readonly HashSet<string> _supportedTargetFormats = new(StringComparer.OrdinalIgnoreCase)
    {
        "pdf"
    };

    public IEnumerable<string> SupportedSourceFormats => _supportedSourceFormats;
    public IEnumerable<string> SupportedTargetFormats => _supportedTargetFormats;

    public DocumentConverterService(ILogger<DocumentConverterService> logger)
    {
        _logger = logger;
    }

    public bool SupportsConversion(string sourceFormat, string targetFormat)
    {
        return _supportedSourceFormats.Contains(sourceFormat)
            && _supportedTargetFormats.Contains(targetFormat);
    }

    public async Task<ConversionResult> ConvertAsync(ConversionRequest request)
    {
        try
        {
            // Validate the request
            var validationError = ValidateRequest(request);
            if (validationError != null)
            {
                return ConversionResult.FailureResult(validationError);
            }

            _logger.LogInformation("Starting conversion from {SourceFormat} to {TargetFormat}",
                request.SourceFormat, request.TargetFormat);

            // Read the uploaded file into a memory stream
            using var inputStream = new MemoryStream();
            await request.File.CopyToAsync(inputStream);
            inputStream.Position = 0;

            // Convert the document
            var pdfBytes = await ConvertWordToPdfAsync(inputStream);

            // Generate output filename
            var originalFileName = Path.GetFileNameWithoutExtension(request.File.FileName);
            var outputFileName = $"{originalFileName}.pdf";

            _logger.LogInformation("Conversion completed successfully. Output: {FileName}", outputFileName);

            return ConversionResult.SuccessResult(pdfBytes, outputFileName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error converting document");
            return ConversionResult.FailureResult($"Conversion failed: {ex.Message}");
        }
    }

    private string? ValidateRequest(ConversionRequest request)
    {
        if (request.File == null || request.File.Length == 0)
        {
            return "No file was uploaded.";
        }

        var extension = Path.GetExtension(request.File.FileName)?.TrimStart('.').ToLowerInvariant();

        if (string.IsNullOrEmpty(extension))
        {
            return "File has no extension.";
        }

        if (!SupportsConversion(extension, request.TargetFormat))
        {
            return $"Conversion from '{extension}' to '{request.TargetFormat}' is not supported.";
        }

        // File size validation (max 50MB)
        const long maxFileSize = 50 * 1024 * 1024;
        if (request.File.Length > maxFileSize)
        {
            return "File size exceeds the maximum allowed size of 50MB.";
        }

        return null;
    }

    private async Task<byte[]> ConvertWordToPdfAsync(Stream inputStream)
    {
        return await Task.Run(() =>
        {
            // Load the Word document
            using var document = new WordDocument(inputStream, FormatType.Automatic);

            // Create a DocIORenderer instance for Word to PDF conversion
            using var renderer = new DocIORenderer();

            // Convert Word document to PDF
            using var pdfDocument = renderer.ConvertToPDF(document);

            // Save PDF to memory stream
            using var outputStream = new MemoryStream();
            pdfDocument.Save(outputStream);

            return outputStream.ToArray();
        });
    }
}
