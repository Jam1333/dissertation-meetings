using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ResearcherVoiceSamples.Commands.Create;

public record CreateResearcherVoiceSampleCommand(
    Guid ResearcherId, 
    FileRequest File) : ICommand<Result<Guid>>;
