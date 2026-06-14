using DissertationMeetings.Application.MeetingMemberRoles.Mappings;
using DissertationMeetings.Application.MeetingMemberRoles.Models;
using DissertationMeetings.Domain.Entities.MeetingMemberRoles;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.MeetingMemberRoles.Queries.GetById;

internal sealed class GetMeetingMemberRoleByIdQueryHandler(
    IMeetingMemberRoleRepository meetingMemberRoleRepository) : IQueryHandler<GetMeetingMemberRoleByIdQuery, Result<MeetingMemberRoleResponse>>
{
    public async ValueTask<Result<MeetingMemberRoleResponse>> Handle(GetMeetingMemberRoleByIdQuery query, CancellationToken cancellationToken)
    {
        MeetingMemberRole? meetingMemberRole = await meetingMemberRoleRepository.GetByIdAsync(query.Id);

        if (meetingMemberRole is null)
        {
            return MeetingMemberRoleErrors.NotFound(query.Id);
        }

        return meetingMemberRole.MapToResponse();
    }
}
