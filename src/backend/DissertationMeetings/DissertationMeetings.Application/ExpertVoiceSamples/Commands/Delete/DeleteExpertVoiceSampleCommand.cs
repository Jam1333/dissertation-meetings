using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.ExpertVoiceSamples.Commands.Delete;

public record DeleteExpertVoiceSampleCommand(Guid Id) : ICommand<Result<Unit>>;
