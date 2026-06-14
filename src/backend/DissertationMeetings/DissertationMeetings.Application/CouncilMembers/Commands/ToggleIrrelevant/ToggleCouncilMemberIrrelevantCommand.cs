using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.CouncilMembers.Commands.ToggleIrrelevant;

public record ToggleCouncilMemberIrrelevantCommand(Guid Id) : ICommand<Result<Unit>>;
