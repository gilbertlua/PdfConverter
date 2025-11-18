namespace PdfConverterLib;

public interface IAspxToPdfService
{
    Task<byte[]> ConvertAspxFileAsync(string aspxFilePath, object? model = null);
}