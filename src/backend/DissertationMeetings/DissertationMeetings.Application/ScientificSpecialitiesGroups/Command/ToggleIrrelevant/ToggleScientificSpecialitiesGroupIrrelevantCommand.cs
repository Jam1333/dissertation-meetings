using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScientificSpecialitiesGroups.Command.ToggleIrrelevant;

public record ToggleScientificSpecialitiesGroupIrrelevantCommand(Guid Id) : ICommand<Result<Unit>>;
