using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.Abstractions.Transcripts;
using DissertationMeetings.Application.DissertationMeetings.Mappings;
using DissertationMeetings.Application.TranscriptJobs.Mappings;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.TranscriptJobs.Commands.Render;

internal sealed class RenderTranscriptJobCommandHandler(
    IDissertationMeetingRepository dissertationMeetingRepository,
    ITranscriptRenderer transcriptRenderer) : ICommandHandler<RenderTranscriptJobCommand, Result<FileResponse>>
{
    public async ValueTask<Result<FileResponse>> Handle(RenderTranscriptJobCommand command, CancellationToken cancellationToken)
    {
        DissertationMeeting? dissertationMeeting = await dissertationMeetingRepository.GetByIdAsync(
            command.DissertationMeetingId,
            true);

        if (dissertationMeeting is null)
        {
            return DissertationMeetingErrors.NotFound(command.DissertationMeetingId);
        }

        var transcriptData = new TranscriptData(
            command.TranscriptJobSegments
                .Select(tjs => tjs.MapToTranscriptSegment()),
            dissertationMeeting.MapToResponse());

        FileResponse transcriptFile;

        if (command.isDebug)
        {
            transcriptFile = await transcriptRenderer.RenderTranscriptDebugAsync(
                transcriptData);
        }
        else
        {
            transcriptFile = await transcriptRenderer.RenderTranscriptAsync(
                transcriptData);
        }

        return transcriptFile;
    }
}
