using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ExpertVoiceSamples.Commands.Create;

public record UploadExpertVoiceSampleCommand(
    Guid ExpertId, 
    FileRequest File) : ICommand<Result<Guid>>;
