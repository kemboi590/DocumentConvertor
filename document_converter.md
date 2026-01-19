# Document Converter - Backend API

A .NET Core Web API for converting documents between different formats, with initial focus on **Word to PDF** conversion.

---

## 📋 Project Overview

This project provides a RESTful API backend that accepts document files (starting with Word documents) and converts them to different formats (starting with PDF). The architecture follows clean code principles with separation of concerns.

---

## 🎯 Current Focus: Word to PDF Conversion

### Conversion Flow

```
┌─────────────┐     ┌──────────────────┐     ┌─────────────────────┐     ┌─────────────┐
│   Client    │────▶│ DocumentController│────▶│DocumentConverterService│────▶│  PDF Output │
│ (Word File) │     │   (API Layer)     │     │   (Business Logic)   │     │   (Bytes)   │
└─────────────┘     └──────────────────┘     └─────────────────────┘     └─────────────┘
```

### Approach

1. **Client uploads Word file** (.docx) via multipart/form-data POST request
2. **Controller receives request** and validates the file type
3. **Service layer processes** the conversion using a document processing library
4. **PDF bytes returned** to client as downloadable file

---

## 🏗️ Architecture

### Project Structure

```
Document Converter/
├── Controllers/
│   └── DocumentController.cs      # API endpoints for document operations
├── Interfaces/
│   └── IDocumentConverterService.cs  # Contract for conversion services
├── Models/
│   ├── ConversionRequest.cs       # Input model for conversion
│   └── ConversionResult.cs        # Output model with result data
├── Services/
│   └── DocumentConverterService.cs   # Implementation of conversion logic
├── Program.cs                     # Application entry point & DI setup
└── appsettings.json               # Configuration
```

### Design Patterns

| Pattern                         | Usage                                                            |
| ------------------------------- | ---------------------------------------------------------------- |
| **Dependency Injection**  | Services registered in `Program.cs`, injected into controllers |
| **Interface Segregation** | `IDocumentConverterService` defines conversion contract        |
| **Repository Pattern**    | Future: for storing conversion history                           |

---

## 📦 Models

### ConversionRequest

```csharp
public class ConversionRequest
{
    public IFormFile File { get; set; }           // The uploaded document
    public string SourceFormat { get; set; }       // e.g., "docx"
    public string TargetFormat { get; set; }       // e.g., "pdf"
}
```

### ConversionResult

```csharp
public class ConversionResult
{
    public bool Success { get; set; }              // Conversion success flag
    public byte[] ConvertedFile { get; set; }      // The converted file bytes
    public string FileName { get; set; }           // Output filename
    public string ContentType { get; set; }        // MIME type (application/pdf)
    public string ErrorMessage { get; set; }       // Error details if failed
}
```

---

## 🔌 API Endpoints

### POST `/api/document/convert`

Converts a document from one format to another.

**Request:**

- Content-Type: `multipart/form-data`
- Body: Word file (.docx)

**Response:**

- Success: PDF file download (application/pdf)
- Error: JSON with error message

**Example using curl:**

```bash
curl -X POST "https://localhost:5001/api/document/convert" \
  -F "file=@document.docx" \
  -o converted.pdf
```

---

## 🛠️ Implementation Approach

### Step 1: Define the Interface

```csharp
public interface IDocumentConverterService
{
    Task<ConversionResult> ConvertAsync(ConversionRequest request);
    bool SupportsConversion(string sourceFormat, string targetFormat);
}
```

### Step 2: Implement the Service

For Word to PDF conversion, we'll use one of these libraries:

| Library                           | Pros                               | Cons                       |
| --------------------------------- | ---------------------------------- | -------------------------- |
| **Syncfusion.DocIO**        | High fidelity, no MS Office needed | Commercial license         |
| **Aspose.Words**            | Excellent quality, cross-platform  | Commercial license         |
| **DocX + iTextSharp**       | Open source                        | Limited formatting support |
| **Open XML SDK + PDFsharp** | Free, Microsoft-backed             | More manual work           |

### Step 3: Controller Implementation

```csharp
[HttpPost("convert")]
public async Task<IActionResult> ConvertDocument([FromForm] IFormFile file)
{
    if (file == null || file.Length == 0)
        return BadRequest("No file uploaded");

    var request = new ConversionRequest
    {
        File = file,
        SourceFormat = "docx",
        TargetFormat = "pdf"
    };

    var result = await _converterService.ConvertAsync(request);

    if (!result.Success)
        return BadRequest(result.ErrorMessage);

    return File(result.ConvertedFile, result.ContentType, result.FileName);
}
```

### Step 4: Register Services (Program.cs)

```csharp
builder.Services.AddScoped<IDocumentConverterService, DocumentConverterService>();
```

---

## 📋 Implementation Checklist

- [ ] Define `IDocumentConverterService` interface with conversion methods
- [ ] Implement `ConversionRequest` model with file and format properties
- [ ] Implement `ConversionResult` model with result data
- [ ] Add NuGet package for document conversion (choose library)
- [ ] Implement `DocumentConverterService` with Word-to-PDF logic
- [ ] Create `DocumentController` endpoint for file upload
- [ ] Register services in `Program.cs`
- [ ] Add file validation (size limits, allowed extensions)
- [ ] Add error handling and logging
- [ ] Write unit tests

---

## 🔐 Security Considerations

1. **File Validation** - Verify file extension and MIME type
2. **File Size Limits** - Configure max upload size in `Program.cs`
3. **Temp File Cleanup** - Delete temporary files after conversion
4. **Input Sanitization** - Validate all input parameters

---

## 🚀 Future Enhancements

- [ ] Support additional formats (Excel, PowerPoint, Images)
- [ ] Batch conversion (multiple files)
- [ ] Async processing with job queue for large files
- [ ] Conversion history and user management
- [ ] Rate limiting and API authentication
- [ ] Cloud storage integration (Azure Blob, AWS S3)

---

## 📚 Recommended NuGet Packages

```xml
<!-- For Word to PDF conversion -->
<PackageReference Include="Syncfusion.DocIORenderer.Net.Core" Version="x.x.x" />
<!-- OR -->
<PackageReference Include="Aspose.Words" Version="x.x.x" />
<!-- OR (Free option) -->
<PackageReference Include="DocumentFormat.OpenXml" Version="x.x.x" />
<PackageReference Include="PdfSharpCore" Version="x.x.x" />
```

---

## 🏃 Getting Started

1. Clone the repository
2. Install required NuGet packages
3. Run the application:
   ```bash
   dotnet run
   ```
4. Access Swagger UI at: `https://localhost:5001/openapi/v1.json`
5. Test the conversion endpoint with a Word file
