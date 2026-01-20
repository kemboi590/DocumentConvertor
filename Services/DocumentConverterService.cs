using Document_Converter.Interfaces;
using Document_Converter.Models;
using Spire.Doc;
using Spire.Pdf;
using System.Text;

namespace Document_Converter.Services;

/// <summary>
/// Service for converting documents between different formats.
/// Uses FreeSpire.Doc for Word to PDF and PDF to Word conversion (free, no license required).
/// Note: Free version has limits of 500 paragraphs and 25 tables per document.
/// </summary>
public class DocumentConverterService : IDocumentConverterService
{
    private readonly ILogger<DocumentConverterService> _logger;

    private static readonly HashSet<string> _supportedSourceFormats = new(StringComparer.OrdinalIgnoreCase)
    {
        "docx", "doc", "pdf"
    };

    private static readonly HashSet<string> _supportedTargetFormats = new(StringComparer.OrdinalIgnoreCase)
    {
        "pdf", "docx", "doc"
    };

    public IEnumerable<string> SupportedSourceFormats => _supportedSourceFormats;
    public IEnumerable<string> SupportedTargetFormats => _supportedTargetFormats;

    public DocumentConverterService(ILogger<DocumentConverterService> logger)
    {
        _logger = logger;
    }

    public bool SupportsConversion(string sourceFormat, string targetFormat)
    {
        // Word to PDF
        if ((sourceFormat.Equals("docx", StringComparison.OrdinalIgnoreCase) ||
             sourceFormat.Equals("doc", StringComparison.OrdinalIgnoreCase)) &&
            targetFormat.Equals("pdf", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        // PDF to Word
        if (sourceFormat.Equals("pdf", StringComparison.OrdinalIgnoreCase) &&
            (targetFormat.Equals("docx", StringComparison.OrdinalIgnoreCase) ||
             targetFormat.Equals("doc", StringComparison.OrdinalIgnoreCase)))
        {
            return true;
        }

        return false;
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

            // Convert the document based on source and target formats
            byte[] convertedBytes;
            string outputFileName;
            string contentType;
            var originalFileName = Path.GetFileNameWithoutExtension(request.File.FileName);
            var sourceFormat = Path.GetExtension(request.File.FileName)?.TrimStart('.').ToLowerInvariant() ?? "";

            if (sourceFormat is "docx" or "doc" && request.TargetFormat.Equals("pdf", StringComparison.OrdinalIgnoreCase))
            {
                // Word to PDF
                convertedBytes = await ConvertWordToPdfAsync(inputStream);
                outputFileName = $"{originalFileName}.pdf";
                contentType = "application/pdf";
            }
            else if (sourceFormat == "pdf" && request.TargetFormat.Equals("docx", StringComparison.OrdinalIgnoreCase))
            {
                // PDF to Word (DOCX)
                convertedBytes = await ConvertPdfToWordAsync(inputStream, Spire.Doc.FileFormat.Docx2016);
                outputFileName = $"{originalFileName}.docx";
                contentType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
            }
            else if (sourceFormat == "pdf" && request.TargetFormat.Equals("doc", StringComparison.OrdinalIgnoreCase))
            {
                // PDF to Word (DOC)
                convertedBytes = await ConvertPdfToWordAsync(inputStream, Spire.Doc.FileFormat.Doc);
                outputFileName = $"{originalFileName}.doc";
                contentType = "application/msword";
            }
            else
            {
                return ConversionResult.FailureResult($"Conversion from '{sourceFormat}' to '{request.TargetFormat}' is not implemented.");
            }

            _logger.LogInformation("Conversion completed successfully. Output: {FileName}", outputFileName);

            return ConversionResult.SuccessResult(convertedBytes, outputFileName, contentType);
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
            // Load the Word document using Spire.Doc
            var document = new Document();
            document.LoadFromStream(inputStream, Spire.Doc.FileFormat.Auto);

            // Save as PDF to memory stream
            using var outputStream = new MemoryStream();
            document.SaveToStream(outputStream, Spire.Doc.FileFormat.PDF);

            return outputStream.ToArray();
        });
    }

    private async Task<byte[]> ConvertPdfToWordAsync(Stream inputStream, Spire.Doc.FileFormat targetFormat)
    {
        return await Task.Run(() =>
        {
            // Load the PDF document using Spire.PDF
            var pdfDocument = new PdfDocument();
            pdfDocument.LoadFromStream(inputStream);

            // Create a temporary file for conversion (Spire.PDF requires file-based conversion)
            var tempPdfPath = Path.GetTempFileName();
            var tempDocPath = Path.ChangeExtension(tempPdfPath, targetFormat == Spire.Doc.FileFormat.Docx2016 ? ".docx" : ".doc");

            try
            {
                // Save PDF to temp file
                pdfDocument.SaveToFile(tempPdfPath);
                pdfDocument.Close();

                // Reload and convert to Word format
                var pdfDoc = new PdfDocument();
                pdfDoc.LoadFromFile(tempPdfPath);

                // Convert PDF to DOC/DOCX using Spire.PDF's built-in conversion
                var pdfTargetFormat = targetFormat == Spire.Doc.FileFormat.Docx2016
                    ? Spire.Pdf.FileFormat.DOCX
                    : Spire.Pdf.FileFormat.DOC;
                pdfDoc.SaveToFile(tempDocPath, pdfTargetFormat);
                pdfDoc.Close();

                // Read the converted file
                var result = File.ReadAllBytes(tempDocPath);
                return result;
            }
            finally
            {
                // Clean up temp files
                if (File.Exists(tempPdfPath)) File.Delete(tempPdfPath);
                if (File.Exists(tempDocPath)) File.Delete(tempDocPath);
            }
        });
    }
}
