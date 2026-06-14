using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using HtmlToOpenXml;
using Microsoft.Playwright;

namespace DissertationMeetings.Infrastructure.FileSystem;

internal sealed class HtmlFileConverter
{
    public async Task<byte[]> ConvertToPdfAsync(string html)
    {
        var playwright = await Playwright.CreateAsync();

        await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = true
        });

        var page = await browser.NewPageAsync();
        await page.SetContentAsync(html);

        var pdfData = await page.PdfAsync(new PagePdfOptions
        {
            Format = "A4",
            PrintBackground = true,
            Margin = new Margin
            {
                Top = "50px",
                Right = "20px",
                Bottom = "50px",
                Left = "20px"
            }
        });

        return pdfData;
    }

    public async Task<byte[]> ConvertToDocxAsync(string html)
    {
        using var memoryStream = new MemoryStream();

        using var wordDocument = WordprocessingDocument.Create(memoryStream,
            WordprocessingDocumentType.Document);

        var mainPart = wordDocument.AddMainDocumentPart();
        mainPart.Document = new Document();

        var body = mainPart.Document.AppendChild(new Body());
        var converter = new HtmlConverter(mainPart);

        // Convert HTML and add to document
        var paragraphs = converter.Parse(html);
        foreach (var paragraph in paragraphs)
        {
            body.AppendChild(paragraph);
        }

        wordDocument.Save();
        return memoryStream.ToArray();
    }
}
