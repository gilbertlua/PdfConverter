namespace PdfConverterLib;

public interface IPdfConverter
{
    Task<byte[]> ConvertHtmlToPdfAsync(string htmlContent);
}