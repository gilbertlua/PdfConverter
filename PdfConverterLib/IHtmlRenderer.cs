namespace PdfConverterLib;

public interface IHtmlRenderer
{
    Task<string> RenderAspxToHtmlAsync(string aspxFilePath, object? model = null);
}