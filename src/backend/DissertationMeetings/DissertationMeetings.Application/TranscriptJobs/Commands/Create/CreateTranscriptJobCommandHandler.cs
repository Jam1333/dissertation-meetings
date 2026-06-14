using DissertationMeetings.Application.Abstractions.Messaging;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using DissertationMeetings.Domain.Entities.TranscriptJobs;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.TranscriptJobs.Commands.Create;

internal sealed class CreateTranscriptJobCommandHandler(
    ITranscriptJobRepository transcriptJobRepository,
    IDissertationMeetingRepository dissertationMeetingRepository,
    IBus bus) : ICommandHandler<CreateTranscriptJobCommand, Result<Guid>>
{
    public async ValueTask<Result<Guid>> Handle(CreateTranscriptJobCommand command, CancellationToken cancellationToken)
    {
        bool dissertationMeetingExists = await dissertationMeetingRepository.ExistsByIdAsync(command.DissertationMeetingId);

        if (!dissertationMeetingExists)
        {
            return DissertationMeetingErrors.NotFound(command.DissertationMeetingId);
        }

        var transcriptJob = TranscriptJob.Create(
            command.AudioFile.FileName,
            await command.AudioFile.ReadAllBytesAsync(),
            command.WithTextUpgrade,
            command.WithSpeakerAssignation,
            command.DissertationMeetingId);

        await transcriptJobRepository.CreateAsync(transcriptJob);

        await bus.PublishAsync(new TranscriptJobExecutedEvent(transcriptJob.Id));

        return transcriptJob.Id;
    }
}
