using DissertationMeetings.Domain.Entities.TranscriptJobs;
using DissertationMeetings.Domain.Primitives;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.TranscriptJobs.Commands.Delete;

internal sealed class DeleteTranscriptJobCommandHandler(
    ITranscriptJobRepository transcriptJobRepository) : ICommandHandler<DeleteTranscriptJobCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(DeleteTranscriptJobCommand command, CancellationToken cancellationToken)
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

        await transcriptJobRepository.DeleteAsync(transcriptJob);

        return Unit.Value;
    }
}
