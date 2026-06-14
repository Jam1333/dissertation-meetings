using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.TranscriptJobs.Models;
using Mediator;

namespace DissertationMeetings.Application.TranscriptJobs.Queries.GetAll;

public record GetAllTranscriptJobsQuery(
    int Page, 
    int PageSize, 
    string? SearchTerm, 
    Guid? DissertationMeetingId,
    bool IgnoreIrrelevant) : IQuery<PagedList<TranscriptJobResponse>>;
