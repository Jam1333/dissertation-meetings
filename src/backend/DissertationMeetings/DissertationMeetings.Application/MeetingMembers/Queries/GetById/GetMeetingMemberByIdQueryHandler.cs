using DissertationMeetings.Application.MeetingMembers.Mappings;
using DissertationMeetings.Application.MeetingMembers.Models;
using DissertationMeetings.Domain.Entities.MeetingMembers;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.MeetingMembers.Queries.GetById;

internal sealed class GetMeetingMemberByIdQueryHandler(
    IMeetingMemberRepository meetingMemberRepository) : IQueryHandler<GetMeetingMemberByIdQuery, Result<MeetingMemberResponse>>
{
    public async ValueTask<Result<MeetingMemberResponse>> Handle(GetMeetingMemberByIdQuery query, CancellationToken cancellationToken)
    {
        MeetingMember? meetingMember = await meetingMemberRepository.GetByIdAsync(query.Id);

        if (meetingMember is null)
        {
            return MeetingMemberErrors.NotFound(query.Id);
        }

        return meetingMember.MapToResponse();
    }
}
