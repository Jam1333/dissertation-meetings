using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ResearcherVoiceSamples.Commands.Delete;

public record DeleteResearcherVoiceSampleCommand(Guid Id) : ICommand<Result<Unit>>;
