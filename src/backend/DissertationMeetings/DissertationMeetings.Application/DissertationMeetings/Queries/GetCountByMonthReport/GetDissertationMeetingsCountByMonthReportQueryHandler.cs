using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.Abstractions.Reports;
using DissertationMeetings.Application.Councils.Mappings;
using DissertationMeetings.Application.DissertationMeetings.Mappings;
using DissertationMeetings.Domain.Abstractions;
using DissertationMeetings.Domain.Entities.Councils;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetings.Queries.GetCountByMonthReport;

internal sealed class GetDissertationMeetingsCountByMonthReportQueryHandler(
    IDissertationMeetingRepository dissertationMeetingRepository,
    ICouncilRepository councilRepository,
    IReportDomainService reportDomainService,
    IReportRenderer reportRenderer) 
    : IQueryHandler<GetDissertationMeetingsCountByMonthReportQuery, Result<FileResponse>>
{
    public async ValueTask<Result<FileResponse>> Handle(GetDissertationMeetingsCountByMonthReportQuery query, CancellationToken cancellationToken)
    {
        Council? council = null;

        if (query.CouncilId is not null && 
            (council = await councilRepository.GetByIdAsync(query.CouncilId.Value)) is null)
        {
            return CouncilErrors.NotFound(query.CouncilId.Value);
        }

        int totalCount = await dissertationMeetingRepository.GetCountAsync(
            councilId: query.CouncilId,
            startDateTime: query.StartDateTime,
            endDateTime: query.EndDateTime,
            ignoreIrrelevant: query.IgnoreIrrelevant);

        List<DissertationMeeting> dissertationMeetings = await dissertationMeetingRepository.GetAllAsync(
            1,
            totalCount,
            councilId: query.CouncilId,
            startDateTime: query.StartDateTime,
            endDateTime: query.EndDateTime,
            ignoreIrrelevant: query.IgnoreIrrelevant);

        Dictionary<int, List<DissertationMeeting>> DissertationMeetingsByMonth = reportDomainService.AggregateDissertationMeetingsByMonth(dissertationMeetings);

        var reportData = new DissertationMeetingsCountByMonthReportData(
            query.CouncilId,
            query.StartDateTime,
            query.EndDateTime,
            query.IgnoreIrrelevant,
            council?.MapToResponse(),
            DissertationMeetingsByMonth.ToDictionary(p => p.Key, p => p.Value.Select(dm => dm.MapToResponse())));

        FileResponse reportFile = await reportRenderer.RenderDissertationMeetingsCountByMonthReportAsync(reportData);

        return reportFile;
    }
}
