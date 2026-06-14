using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.TranscriptJobs.Mappings;
using DissertationMeetings.Application.TranscriptJobs.Models;
using DissertationMeetings.Domain.Entities.TranscriptJobs;
using Mediator;

namespace DissertationMeetings.Application.TranscriptJobs.Queries.GetAll;

internal sealed class GetAllTranscriptJobsQueryHandler(
    ITranscriptJobRepository transcriptJobRepository) : IQueryHandler<GetAllTranscriptJobsQuery, PagedList<TranscriptJobResponse>>
{
    public async ValueTask<PagedList<TranscriptJobResponse>> Handle(GetAllTranscriptJobsQuery query, CancellationToken cancellationToken)
    {
        List<TranscriptJob> transcriptJobs = await transcriptJobRepository.GetAllAsync(
            query.Page,
            query.PageSize,
            query.SearchTerm,
            query.DissertationMeetingId,
            query.IgnoreIrrelevant);

        int totalCount = await transcriptJobRepository.GetCountAsync(
            query.SearchTerm,
            query.DissertationMeetingId,
            query.IgnoreIrrelevant);

        var transcriptJobsList = PagedList<TranscriptJobResponse>.Create(
            query.Page,
            query.PageSize,
            totalCount,
            transcriptJobs.Select(tj => tj.MapToResponse()));

        return transcriptJobsList;
    }
}
