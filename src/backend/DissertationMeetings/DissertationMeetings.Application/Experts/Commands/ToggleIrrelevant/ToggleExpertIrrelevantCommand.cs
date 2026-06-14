using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Experts.Commands.ToggleIrrelevant;

public record ToggleExpertIrrelevantCommand(Guid Id) : ICommand<Result<Unit>>;
