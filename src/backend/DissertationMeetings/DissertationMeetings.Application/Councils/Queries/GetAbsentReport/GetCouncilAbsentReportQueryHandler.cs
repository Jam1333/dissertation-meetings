using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.Abstractions.Reports;
using DissertationMeetings.Application.CouncilMembers.Mappings;
using DissertationMeetings.Application.Councils.Mappings;
using DissertationMeetings.Application.DissertationMeetings.Mappings;
using DissertationMeetings.Domain.Abstractions;
using DissertationMeetings.Domain.Entities.CouncilMembers;
using DissertationMeetings.Domain.Entities.Councils;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Councils.Queries.GetAbsentReport;

internal sealed class GetCouncilAbsentReportQueryHandler(
    ICouncilRepository councilRepository,
    IDissertationMeetingRepository dissertationMeetingRepository,
    IReportDomainService reportDomainService,
    IReportRenderer reportRenderer) : IQueryHandler<GetCouncilAbsentReportQuery, Result<FileResponse>>
{
    public async ValueTask<Result<FileResponse>> Handle(GetCouncilAbsentReportQuery query, CancellationToken cancellationToken)
    {
        Council? council = await councilRepository.GetByIdAsync(query.CouncilId, includeMembers: true);

        if (council is null)
        {
            return CouncilErrors.NotFound(query.CouncilId);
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
            ignoreIrrelevant: query.IgnoreIrrelevant,
            includeMembers: true);

        Dictionary<CouncilMember, int> absencesCount = reportDomainService.GetAbsencesCount(
            council.CouncilMembers, 
            dissertationMeetings);

        var reportData = new AbsentReportData(
            query.CouncilId,
            query.StartDateTime,
            query.EndDateTime,
            query.IgnoreIrrelevant,
            council.MapToResponse(),
            dissertationMeetings.Select(dm => dm.MapToResponse()),
            absencesCount.ToDictionary(p => p.Key.MapToResponse(), p => p.Value));

        FileResponse reportFile = await reportRenderer.RenderAbsentReportAsync(reportData);

        return reportFile;
    }
}
