using DissertationMeetings.Application.DissertationMeetings.Mappings;
using DissertationMeetings.Application.DissertationMeetings.Models;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetings.Queries.GetById;

internal sealed class GetDissertationMeetingByIdQueryHandler(
    IDissertationMeetingRepository dissertationMeetingRepository) : IQueryHandler<GetDissertationMeetingByIdQuery, Result<DissertationMeetingResponse>>
{
    public async ValueTask<Result<DissertationMeetingResponse>> Handle(GetDissertationMeetingByIdQuery query, CancellationToken cancellationToken)
    {
        DissertationMeeting? dissertationMeeting = await dissertationMeetingRepository.GetByIdAsync(
            query.Id, 
            query.IncludeMembers, 
            query.IncludeDocuments);

        if (dissertationMeeting is null)
        {
            return DissertationMeetingErrors.NotFound(query.Id);
        }

        return dissertationMeeting.MapToResponse();
    }
}
