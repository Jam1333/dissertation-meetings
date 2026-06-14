using DissertationMeetings.Application.TranscriptJobs.Mappings;
using DissertationMeetings.Application.TranscriptJobs.Models;
using DissertationMeetings.Domain.Entities.TranscriptJobs;
using DissertationMeetings.Domain.ResultPattern;
using Mediator;

namespace DissertationMeetings.Application.TranscriptJobs.Queries.GetById;

internal sealed class GetTranscriptJobByIdQueryHandler(
    ITranscriptJobRepository transcriptJobRepository) : IQueryHandler<GetTranscriptJobByIdQuery, Result<TranscriptJobResponse>>
{
    public async ValueTask<Result<TranscriptJobResponse>> Handle(GetTranscriptJobByIdQuery query, CancellationToken cancellationToken)
    {
        TranscriptJob? transcriptJob = await transcriptJobRepository.GetByIdAsync(query.Id);

        if (transcriptJob is null)
        {
            return TranscriptJobErrors.NotFound(query.Id);
        }

        return transcriptJob.MapToResponse();
    }
}
