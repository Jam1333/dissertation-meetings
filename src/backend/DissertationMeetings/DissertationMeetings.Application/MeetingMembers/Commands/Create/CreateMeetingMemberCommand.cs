using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.MeetingMembers.Commands.Create;

public record CreateMeetingMemberCommand(
    Guid DissertationMeetingId, 
    Guid CouncilMemberId,
    Guid MeetingMemberRoleId,
    string ParticipationStatus, 
    string PresenceStatus) : ICommand<Result<Guid>>;
