using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.TranscriptJobs.Mappings;
using DissertationMeetings.Domain.Entities.TranscriptJobs;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.TranscriptJobs.Queries.GetAudioFileById;

internal sealed class GetTranscriptJobAudioFileQueryHandler(
    ITranscriptJobRepository transcriptJobRepository) : IQueryHandler<GetTranscriptJobAudioFileQuery, Result<FileResponse>>
{
    public async ValueTask<Result<FileResponse>> Handle(GetTranscriptJobAudioFileQuery query, CancellationToken cancellationToken)
    {
        TranscriptJob? transcriptJob = await transcriptJobRepository.GetByIdAsync(
            query.Id, 
            includeAudio: true);

        if (transcriptJob is null)
        {
            return TranscriptJobErrors.NotFound(query.Id);
        }

        return transcriptJob.MapToAudioFileResponse();
    }
}
