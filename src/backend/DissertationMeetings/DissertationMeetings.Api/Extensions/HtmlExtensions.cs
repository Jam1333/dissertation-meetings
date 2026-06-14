using Microsoft.Playwright;

namespace DissertationMeetings.Api.Extensions;

public static class HtmlExtensions
{
    public static async Task<byte[]> HtmlStringToPDF(string html)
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
}
