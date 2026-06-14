using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.TranscriptJobs.Commands.Delete;

public record DeleteTranscriptJobCommand(Guid Id) : ICommand<Result<Unit>>;
