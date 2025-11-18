using System.Web;
namespace PdfConverterLib;

public class HtmlRenderer:IHtmlRenderer
{
    public Task<string> RenderAspxToHtmlAsync(string aspxFilePath, object? model = null)
    {
        if (!File.Exists(aspxFilePath))
            throw new FileNotFoundException("ASPX file not found.", aspxFilePath);

        using var writer = new StringWriter();
        var page = new Page();

        if (model != null)
            page.Items["Model"] = model;

        HttpContext.Current = new HttpContext(
            new HttpRequest("", "http://localhost/", ""),
            new HttpResponse(writer)
        );

        page.ProcessRequest(HttpContext.Current);

        return Task.FromResult(writer.ToString());
    }
}