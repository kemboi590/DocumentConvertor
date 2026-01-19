using Microsoft.AspNetCore.Http;

namespace Document_Converter.Models;

/// <summary>
/// Represents a request to convert a document from one format to another.
/// </summary>
public class ConversionRequest
{
    /// <summary>
    /// The uploaded document file.
    /// </summary>
    public required IFormFile File { get; set; }

    /// <summary>
    /// Source format (e.g., "docx", "doc").
    /// </summary>
    public string SourceFormat { get; set; } = "docx";

    /// <summary>
    /// Target format (e.g., "pdf").
    /// </summary>
    public string TargetFormat { get; set; } = "pdf";
}
