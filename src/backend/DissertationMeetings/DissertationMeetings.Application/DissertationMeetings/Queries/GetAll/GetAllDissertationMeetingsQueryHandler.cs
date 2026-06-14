using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.DissertationMeetings.Mappings;
using DissertationMeetings.Application.DissertationMeetings.Models;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetings.Queries.GetAll;

internal sealed class GetAllDissertationMeetingsQueryHandler(
    IDissertationMeetingRepository dissertationMeetingRepository) : IQueryHandler<GetAllDissertationMeetingsQuery, PagedList<DissertationMeetingResponse>>
{
    public async ValueTask<PagedList<DissertationMeetingResponse>> Handle(GetAllDissertationMeetingsQuery query, CancellationToken cancellationToken)
    {
        List<DissertationMeeting> dissertationMeetings = await dissertationMeetingRepository.GetAllAsync(
            query.Page,
            query.PageSize,
            query.SearchTerm,
            query.ApplicantId,
            query.CouncilSpecialityId,
            query.CouncilId,
            query.IncludeMembers,
            query.StartDateTime,
            query.EndDateTime,
            query.IgnoreIrrelevant);

        int totalCount = await dissertationMeetingRepository.GetCountAsync(
            query.SearchTerm, 
            query.ApplicantId, 
            query.CouncilSpecialityId,
            query.CouncilId,
            query.StartDateTime,
            query.EndDateTime,
            query.IgnoreIrrelevant);

        var dissertationMeetingsList = PagedList<DissertationMeetingResponse>.Create(
            query.Page, 
            query.PageSize, 
            totalCount, 
            dissertationMeetings.Select(dm => dm.MapToResponse()));

        return dissertationMeetingsList;
    }
}
