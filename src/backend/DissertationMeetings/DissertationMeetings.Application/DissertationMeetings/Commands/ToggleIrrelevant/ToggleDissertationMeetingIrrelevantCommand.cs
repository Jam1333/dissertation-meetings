using DissertationMeetings.Domain.ResultPattern;
using Mediator;
using System.Windows.Input;

namespace DissertationMeetings.Application.DissertationMeetings.Commands.ToggleIrrelevant;

public record ToggleDissertationMeetingIrrelevantCommand(Guid Id) : ICommand<Result<Unit>>;
