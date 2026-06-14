using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.MeetingMemberRoles.Commands.Create;

public record CreateMeetingMemberRoleCommand(string Name) : ICommand<Result<Guid>>;
