using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.DissertationMeetingResults.Commands.ToggleIrrelevant;

public record ToggleDissertationMeetingResultIrrelevantCommand(Guid Id) : ICommand<Result<Unit>>;
