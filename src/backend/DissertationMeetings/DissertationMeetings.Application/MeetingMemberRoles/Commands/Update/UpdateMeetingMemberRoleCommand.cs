using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.MeetingMemberRoles.Commands.Update;

public record UpdateMeetingMemberRoleCommand(
    Guid Id, 
    string Name) : ICommand<Result<Unit>>;
