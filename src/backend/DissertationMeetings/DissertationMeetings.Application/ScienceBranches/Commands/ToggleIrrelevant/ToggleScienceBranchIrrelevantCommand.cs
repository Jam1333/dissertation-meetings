using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScienceBranches.Commands.ToggleIrrelevant;

public record ToggleScienceBranchIrrelevantCommand(Guid Id) : ICommand<Result<Unit>>;
