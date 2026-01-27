# 📄 Document Converter API

A robust .NET Core Web API for converting documents between different formats with initial support for **Word ↔ PDF** conversion.

[![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)

## ✨ Features

- 🔄 **Bidirectional Conversion**: Word to PDF and PDF to Word
- 📤 **Simple File Upload**: RESTful API with multipart/form-data support
- 🎯 **Multiple Formats**: Supports `.docx`, `.doc`, and `.pdf` files
- 🏗️ **Clean Architecture**: Interface-based design with dependency injection
- ⚡ **Async Processing**: Efficient async/await implementation
- 🔒 **File Validation**: Size limits (50MB) and format validation
- 📝 **OpenAPI Documentation**: Swagger UI for easy API testing
- 🪶 **Free Library**: Uses FreeSpire.Doc (no license required)

## 🚀 Quick Start

### Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download) or later
- Your favorite IDE (Visual Studio, VS Code, or Rider)

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/kemboi590/DocumentConvertor.git
   cd DocumentConvertor
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Run the application**
   ```bash
   dotnet run
   ```

4. **Access the API**
   - Base URL: `https://localhost:5001`
   - Swagger UI: `https://localhost:5001/swagger` (if configured)
   - OpenAPI spec: `https://localhost:5001/openapi/v1.json`

## 📖 API Endpoints

### 1. Convert Word to PDF

**POST** `/api/document/convert`

Converts a Word document (.docx or .doc) to PDF format.

**Request:**
```bash
curl -X POST "https://localhost:5001/api/document/convert" \
  -F "file=@document.docx" \
  -o converted.pdf
```

**Response:**
- Success: PDF file download (application/pdf)
- Error: JSON problem details with error message

---

### 2. Convert PDF to Word

**POST** `/api/document/convert/pdf-to-word`

Converts a PDF document to Word format (.docx or .doc).

**Request:**
```bash
curl -X POST "https://localhost:5001/api/document/convert/pdf-to-word" \
  -F "file=@document.pdf" \
  -F "targetFormat=docx" \
  -o converted.docx
```

**Parameters:**
- `file` (required): The PDF file to convert
- `targetFormat` (optional): Target format - "docx" (default) or "doc"

**Response:**
- Success: Word file download (application/vnd.openxmlformats-officedocument.wordprocessingml.document)
- Error: JSON problem details with error message

---

### 3. Get Supported Formats

**GET** `/api/document/formats`

Returns the list of supported source and target formats.

**Response:**
```json
{
  "sourceFormats": ["docx", "doc", "pdf"],
  "targetFormats": ["pdf", "docx", "doc"]
}
```

## 🏗️ Architecture

### Project Structure

```
DocumentConvertor/
├── Controllers/
│   └── DocumentController.cs          # API endpoints
├── Interfaces/
│   └── IDocumentConverterService.cs   # Service contract
├── Models/
│   ├── ConversionRequest.cs           # Input model
│   └── ConversionResult.cs            # Output model
├── Services/
│   └── DocumentConverterService.cs    # Conversion logic
├── Program.cs                         # App configuration & DI
└── appsettings.json                   # Configuration
```

### Design Patterns

| Pattern | Implementation |
|---------|----------------|
| **Dependency Injection** | Services registered in `Program.cs` and injected into controllers |
| **Interface Segregation** | `IDocumentConverterService` defines clear conversion contract |
| **Factory Pattern** | Static factory methods in `ConversionResult` for success/failure |
| **Repository Pattern** | Ready for future implementation of conversion history |

### Key Components

#### 1. **ConversionRequest Model**
```csharp
public class ConversionRequest
{
    public required IFormFile File { get; set; }
    public string SourceFormat { get; set; } = "docx";
    public string TargetFormat { get; set; } = "pdf";
}
```

#### 2. **ConversionResult Model**
```csharp
public class ConversionResult
{
    public bool Success { get; set; }
    public byte[]? ConvertedFile { get; set; }
    public string? FileName { get; set; }
    public string ContentType { get; set; }
    public string? ErrorMessage { get; set; }
}
```

#### 3. **IDocumentConverterService Interface**
```csharp
public interface IDocumentConverterService
{
    Task<ConversionResult> ConvertAsync(ConversionRequest request);
    bool SupportsConversion(string sourceFormat, string targetFormat);
    IEnumerable<string> SupportedSourceFormats { get; }
    IEnumerable<string> SupportedTargetFormats { get; }
}
```

## 🔧 Configuration

### File Size Limits

Maximum upload size is configured in `Program.cs`:

```csharp
builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 50 * 1024 * 1024; // 50MB
});
```

### Supported Conversions

| Source Format | Target Format | Status |
|---------------|---------------|--------|
| `.docx` | `.pdf` | ✅ Supported |
| `.doc` | `.pdf` | ✅ Supported |
| `.pdf` | `.docx` | ✅ Supported |
| `.pdf` | `.doc` | ✅ Supported |

## 📦 Dependencies

The project uses **FreeSpire.Doc** for document conversion:

```xml
<PackageReference Include="FreeSpire.Doc" Version="x.x.x" />
```

**Note:** The free version has limitations:
- Maximum 500 paragraphs per document
- Maximum 25 tables per document

For production use with large documents, consider commercial alternatives:
- [Syncfusion.DocIO](https://www.syncfusion.com/document-processing/word-framework/net)
- [Aspose.Words](https://products.aspose.com/words/net/)

## 🔐 Security Considerations

- ✅ File extension validation
- ✅ MIME type verification
- ✅ File size limits (50MB default)
- ✅ Automatic temporary file cleanup
- ✅ Input sanitization
- ⚠️ **Production**: Add authentication/authorization
- ⚠️ **Production**: Implement rate limiting
- ⚠️ **Production**: Add virus scanning for uploaded files

## 🧪 Testing

### Using cURL

**Convert Word to PDF:**
```bash
curl -X POST https://localhost:5001/api/document/convert \
  -H "accept: application/pdf" \
  -H "Content-Type: multipart/form-data" \
  -F "file=@test.docx" \
  -o output.pdf
```

**Convert PDF to Word:**
```bash
curl -X POST https://localhost:5001/api/document/convert/pdf-to-word \
  -H "accept: application/vnd.openxmlformats-officedocument.wordprocessingml.document" \
  -H "Content-Type: multipart/form-data" \
  -F "file=@test.pdf" \
  -F "targetFormat=docx" \
  -o output.docx
```

### Using Postman

1. Select **POST** request
2. Enter URL: `https://localhost:5001/api/document/convert`
3. Go to **Body** → **form-data**
4. Add key `file` with type **File**
5. Upload your document
6. Click **Send**
7. Save the response as a file

## 🚀 Roadmap

### Planned Features

- [ ] Support for additional formats:
  - Excel (.xlsx, .xls) ↔ PDF
  - PowerPoint (.pptx, .ppt) ↔ PDF
  - Images (JPG, PNG) ↔ PDF
- [ ] Batch conversion (multiple files)
- [ ] Async job queue for large files
- [ ] Conversion history and analytics
- [ ] User authentication & API keys
- [ ] Rate limiting
- [ ] Cloud storage integration (Azure Blob, AWS S3)
- [ ] Docker containerization
- [ ] Unit and integration tests

## 🤝 Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

1. Fork the repository
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 👤 Author

**Kemboi590**

- GitHub: [@kemboi590](https://github.com/kemboi590)

## ⭐ Show your support

Give a ⭐️ if this project helped you!

## 📝 Notes

- The free version of Spire.Doc has limitations on document size
- For production use with larger documents, consider commercial libraries
- Temporary files are automatically cleaned up after conversion
- All conversions are performed in-memory for better performance

---

**Built with ❤️ using .NET Core**
