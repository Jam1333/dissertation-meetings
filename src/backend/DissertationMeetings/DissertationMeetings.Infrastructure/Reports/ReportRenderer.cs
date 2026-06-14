using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.Abstractions.Reports;
using DissertationMeetings.Infrastructure.FileSystem;
using Razor.Templating.Core;

namespace DissertationMeetings.Infrastructure.Reports;

internal sealed class ReportRenderer(
    HtmlFileConverter htmlConverter) : IReportRenderer
{
    public async Task<FileResponse> RenderAbsentReportAsync(AbsentReportData reportData)
    {
        string html = await RazorTemplateEngine.RenderAsync("/Views/Reports/CouncilAbsentReport.cshtml", reportData);

        byte[] fileContent = await htmlConverter.ConvertToPdfAsync(html);

        return new FileResponse(
            $"council-absent-report-{Guid.NewGuid()}.pdf",
            fileContent);
    }

    public async Task<FileResponse> RenderDissertationMeetingsCountByMonthReportAsync(DissertationMeetingsCountByMonthReportData reportData)
    {
        string html = await RazorTemplateEngine.RenderAsync("/Views/Reports/DissertationMeetingsByMonthReport.cshtml", reportData);

        byte[] fileContent = await htmlConverter.ConvertToPdfAsync(html);

        return new FileResponse(
            $"dissertation-meetings-by-month-report-{Guid.NewGuid()}.pdf",
            fileContent);
    }
}
