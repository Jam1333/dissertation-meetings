using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ExpertVoiceSamples.Commands.ToggleIrrelevant;

public record ToggleExpertVoiceSampleIrrelevantCommand(Guid Id) : ICommand<Result<Unit>>;
