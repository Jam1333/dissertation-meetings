using DissertationMeetings.Application.Abstractions.Helpers;

namespace DissertationMeetings.Application.Abstractions.Reports;

public interface IReportRenderer
{
    Task<FileResponse> RenderAbsentReportAsync(
        AbsentReportData reportData);
    Task<FileResponse> RenderDissertationMeetingsCountByMonthReportAsync(
        DissertationMeetingsCountByMonthReportData reportData);
}
