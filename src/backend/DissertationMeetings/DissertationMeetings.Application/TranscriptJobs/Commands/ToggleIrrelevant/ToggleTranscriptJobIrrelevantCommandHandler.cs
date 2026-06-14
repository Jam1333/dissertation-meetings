using DissertationMeetings.Domain.Entities.TranscriptJobs;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.TranscriptJobs.Commands.ToggleIrrelevant;

internal sealed class ToggleTranscriptJobIrrelevantCommandHandler(
    ITranscriptJobRepository transcriptJobRepository) : ICommandHandler<ToggleTranscriptJobIrrelevantCommand, Result<Unit>>
{
    public async ValueTask<Result<Unit>> Handle(ToggleTranscriptJobIrrelevantCommand command, CancellationToken cancellationToken)
    {
        TranscriptJob? transcriptJob = await transcriptJobRepository.GetByIdAsync(command.Id);

        if (transcriptJob is null)
        {
            return TranscriptJobErrors.NotFound(command.Id);
        }

        transcriptJob.ToggleIrrelevantFlag();

        await transcriptJobRepository.UpdateAsync(transcriptJob);

        return Unit.Value;
    }
}
