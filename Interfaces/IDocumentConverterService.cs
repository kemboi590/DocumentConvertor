using Document_Converter.Models;

namespace Document_Converter.Interfaces;

/// <summary>
/// Defines the contract for document conversion services.
/// </summary>
public interface IDocumentConverterService
{
    /// <summary>
    /// Converts a document from one format to another.
    /// </summary>
    /// <param name="request">The conversion request containing the file and format info.</param>
    /// <returns>A result containing the converted file or error information.</returns>
    Task<ConversionResult> ConvertAsync(ConversionRequest request);

    /// <summary>
    /// Checks if the conversion between the specified formats is supported.
    /// </summary>
    /// <param name="sourceFormat">The source file format (e.g., "docx").</param>
    /// <param name="targetFormat">The target file format (e.g., "pdf").</param>
    /// <returns>True if the conversion is supported; otherwise, false.</returns>
    bool SupportsConversion(string sourceFormat, string targetFormat);

    /// <summary>
    /// Gets the list of supported source formats.
    /// </summary>
    IEnumerable<string> SupportedSourceFormats { get; }

    /// <summary>
    /// Gets the list of supported target formats.
    /// </summary>
    IEnumerable<string> SupportedTargetFormats { get; }
}
