using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.MeetingMemberRoles.Commands.ToggleIrrelevant;

public record ToggleMeetingMemberRoleIrrelevantCommand(Guid Id) : ICommand<Result<Unit>>;
