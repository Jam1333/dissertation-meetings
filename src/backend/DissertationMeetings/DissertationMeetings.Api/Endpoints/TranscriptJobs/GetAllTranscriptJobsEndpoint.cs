using Ardalis.ApiEndpoints;
using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.TranscriptJobs.Models;
using DissertationMeetings.Application.TranscriptJobs.Queries.GetAll;
using DissertationMeetings.Domain.Entities.TranscriptJobs;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.TranscriptJobs;

public class GetAllTranscriptJobsRequest
{
    [FromQuery]
    public int Page { get; init; }
    [FromQuery]
    public int PageSize { get; init; }
    [FromQuery]
    public string? SearchTerm { get; init; }
    [FromQuery]
    public Guid? DissertationMeetingId { get; init; }
    [FromQuery]
    public bool IgnoreIrrelevant { get; init; }
}

public sealed class GetAllTranscriptJobsEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetAllTranscriptJobsRequest>
    .WithActionResult<PagedList<TranscriptJobResponse>>
{
    [HttpGet("/transcript-jobs")]
    [Tags(nameof(TranscriptJob))]
    public override async Task<ActionResult<PagedList<TranscriptJobResponse>>> HandleAsync(
        GetAllTranscriptJobsRequest request, 
        CancellationToken cancellationToken = default)
    {
        var query = new GetAllTranscriptJobsQuery(
            request.Page,
            request.PageSize,
            request.SearchTerm,
            request.DissertationMeetingId,
            request.IgnoreIrrelevant);

        var result = await mediator.Send(
            query);

        return Ok(result);
    }
}
