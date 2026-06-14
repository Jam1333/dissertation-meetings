using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.MeetingMembers.Commands.Update;

public record UpdateMeetingMemberCommand(
    Guid Id, 
    string ParticipationStatus, 
    string PresenceStatus) : ICommand<Result<Unit>>;
