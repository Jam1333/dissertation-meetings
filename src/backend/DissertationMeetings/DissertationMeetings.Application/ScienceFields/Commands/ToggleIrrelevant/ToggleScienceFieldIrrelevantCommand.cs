using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ScienceFields.Commands.ToggleIrrelevant;

public record ToggleScienceFieldIrrelevantCommand(Guid Id) : ICommand<Result<Unit>>;
