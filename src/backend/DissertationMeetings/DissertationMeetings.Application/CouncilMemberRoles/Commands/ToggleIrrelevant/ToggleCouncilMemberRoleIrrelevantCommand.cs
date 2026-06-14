using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.CouncilMemberRoles.Commands.ToggleIrrelevant;

public record ToggleCouncilMemberRoleIrrelevantCommand(Guid Id) : ICommand<Result<Unit>>;
