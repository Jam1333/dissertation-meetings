using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.DissertationMeetingResults.Models;
using DissertationMeetings.Application.DissertationMeetingResults.Queries.GetAll;
using DissertationMeetings.Application.DissertationMeetingResults.Queries.GetById;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.DissertationMeetingResults;

public record GetAllDissertationMeetingResultsRequest
{
    [FromQuery]
    public int Page { get; init; }
    [FromQuery]
    public int PageSize { get; init; }
    [FromQuery]
    public bool IgnoreIrrelevant { get; init; }
}

public sealed class GetAllDissertationMeetingResultsEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetAllDissertationMeetingResultsRequest>
    .WithActionResult<PagedList<DissertationMeetingResultResponse>>
{
    [HttpGet("/dissertation-meeting-results")]
    [Tags(nameof(DissertationMeetingResult))]
    public override async Task<ActionResult<PagedList<DissertationMeetingResultResponse>>> HandleAsync(
        GetAllDissertationMeetingResultsRequest request, 
        CancellationToken cancellationToken = default)
    {
        var query = new GetAllDissertationMeetingResultsQuery(
            request.Page,
            request.PageSize,
            request.IgnoreIrrelevant);

        var result = await mediator.Send(query);

        return Ok(result);
    }
}
