using DissertationMeetings.Application.Abstractions.Messaging;
using DissertationMeetings.Domain.Entities.TranscriptJobs;
using DissertationMeetings.Domain.Primitives;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.TranscriptJobs.Commands.Retry;

internal sealed class RetryTranscriptJobCommandHandler(
    ITranscriptJobRepository transcriptJobRepository,
    IBus bus) : ICommandHandler<RetryTranscriptJobCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(RetryTranscriptJobCommand command, CancellationToken cancellationToken)
    {
        TranscriptJob? transcriptJob = await transcriptJobRepository.GetByIdAsync(command.Id);

        if (transcriptJob is null)
        {
            return TranscriptJobErrors.NotFound(command.Id);
        }

        if (transcriptJob.Status == JobStatus.InProcess)
        {
            return TranscriptJobErrors.JobInProcess(command.Id);
        }

        transcriptJob.Retry();

        await transcriptJobRepository.UpdateAsync(transcriptJob);

        await bus.PublishAsync(new TranscriptJobExecutedEvent(transcriptJob.Id));

        return Unit.Value;
    }
}
