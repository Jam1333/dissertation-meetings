using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.DissertationMeetingResults.Mappings;
using DissertationMeetings.Application.DissertationMeetingResults.Models;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetingResults.Queries.GetAll;

internal sealed class GetAllDissertationMeetingResultsQueryHandler(
    IDissertationMeetingResultRepository dissertationMeetingResultRepository) : IQueryHandler<GetAllDissertationMeetingResultsQuery, PagedList<DissertationMeetingResultResponse>>
{
    public async ValueTask<PagedList<DissertationMeetingResultResponse>> Handle(GetAllDissertationMeetingResultsQuery query, CancellationToken cancellationToken)
    {
        List<DissertationMeetingResult> dissertationMeetingResults = await dissertationMeetingResultRepository.GetAllAsync(
            query.Page, 
            query.PageSize, 
            query.IgnoreIrrelevant);

        int totalCount = await dissertationMeetingResultRepository.GetCountAsync(query.IgnoreIrrelevant);

        var dissertationMeetingResultsList = PagedList<DissertationMeetingResultResponse>.Create(
            query.Page,
            query.PageSize,
            totalCount,
            dissertationMeetingResults.Select(dmr => dmr.MapToResponse()));

        return dissertationMeetingResultsList;
    }
}
