using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.SpecialityScienceBranches.Commands.ToggleIrrelevant;

public record ToggleSpecialityScienceBranchIrrelevantCommand(Guid Id) : ICommand<Result<Unit>>;
