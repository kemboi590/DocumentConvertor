namespace Document_Converter.Models;

/// <summary>
/// Represents the result of a document conversion operation.
/// </summary>
public class ConversionResult
{
    /// <summary>
    /// Indicates whether the conversion was successful.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// The converted file as a byte array.
    /// </summary>
    public byte[]? ConvertedFile { get; set; }

    /// <summary>
    /// The output filename with appropriate extension.
    /// </summary>
    public string? FileName { get; set; }

    /// <summary>
    /// The MIME content type of the converted file.
    /// </summary>
    public string ContentType { get; set; } = "application/pdf";

    /// <summary>
    /// Error message if the conversion failed.
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// Creates a successful conversion result.
    /// </summary>
    public static ConversionResult SuccessResult(byte[] fileBytes, string fileName, string contentType = "application/pdf")
    {
        return new ConversionResult
        {
            Success = true,
            ConvertedFile = fileBytes,
            FileName = fileName,
            ContentType = contentType
        };
    }

    /// <summary>
    /// Creates a failed conversion result.
    /// </summary>
    public static ConversionResult FailureResult(string errorMessage)
    {
        return new ConversionResult
        {
            Success = false,
            ErrorMessage = errorMessage
        };
    }
}
