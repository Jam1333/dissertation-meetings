using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.Councils.Commands.ToggleIrrelevant;

public record ToggleCouncilIrrelevantCommand(Guid Id) : ICommand<Result<Unit>>;
