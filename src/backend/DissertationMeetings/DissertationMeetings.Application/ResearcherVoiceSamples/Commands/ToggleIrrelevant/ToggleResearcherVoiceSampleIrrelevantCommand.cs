using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ResearcherVoiceSamples.Commands.ToggleIrrelevant;

public record ToggleResearcherVoiceSampleIrrelevantCommand(Guid Id) : ICommand<Result<Unit>>;
