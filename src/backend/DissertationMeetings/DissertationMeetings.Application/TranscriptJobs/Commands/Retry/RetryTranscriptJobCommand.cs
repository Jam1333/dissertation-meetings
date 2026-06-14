using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.TranscriptJobs.Commands.Retry;

public record RetryTranscriptJobCommand(Guid Id) : ICommand<Result<Unit>>;
