using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.TranscriptJobs.Mappings;
using DissertationMeetings.Domain.Entities.TranscriptJobs;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.TranscriptJobs.Queries.GetTranscriptFileById;

internal sealed class GetTranscriptJobTranscriptFileQueryHandler(
    ITranscriptJobRepository transcriptJobRepository) : IQueryHandler<GetTranscriptJobTranscriptFileQuery, Result<FileResponse>>
{
    public async ValueTask<Result<FileResponse>> Handle(GetTranscriptJobTranscriptFileQuery query, CancellationToken cancellationToken)
    {
        TranscriptJob? transcriptJob;

        if (query.IsDebug)
        {
            transcriptJob = await transcriptJobRepository.GetByIdAsync(query.Id, includeTranscriptDebug: true);
        }
        else
        {
            transcriptJob = await transcriptJobRepository.GetByIdAsync(query.Id, includeTranscript: true);
        }

        if (transcriptJob is null)
        {
            return TranscriptJobErrors.NotFound(query.Id);
        }

        FileResponse? transcriptFile = null;

        if (query.IsDebug)
        {
            transcriptFile = transcriptJob.MapToTranscriptDebugFileResponse();
        }
        else
        {
            transcriptFile = transcriptJob.MapToTranscriptFileResponse();
        }

        if (transcriptFile is null)
        {
            return TranscriptJobErrors.ResultNotFound(transcriptJob.Id);
        }

        return transcriptFile;
    }
}
