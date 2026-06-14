using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.MeetingMemberRoles.Commands.Delete;

public record DeleteMeetingMemberRoleCommand(Guid Id) : ICommand<Result<Unit>>;
