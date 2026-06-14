using Ardalis.ApiEndpoints;
using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.Researchers.Models;
using DissertationMeetings.Application.Researchers.Queries.GetAll;
using DissertationMeetings.Domain.Entities.Researchers;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.Researchers;

public class GetAllResearchersRequest
{
    [FromQuery]
    public int Page { get; init; }
    [FromQuery]
    public int PageSize { get; init; }
    [FromQuery]
    public string? SearchTerm { get; init; }
    [FromQuery]
    public bool IncludeVoiceSample { get; init; }
    [FromQuery]
    public bool IgnoreIrrelevant { get; init; }
}

public sealed class GetAllResearchersEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetAllResearchersRequest>
    .WithActionResult<PagedList<ResearcherResponse>>
{
    [HttpGet("/researchers")]
    [Tags(nameof(Researcher))]
    public override async Task<ActionResult<PagedList<ResearcherResponse>>> HandleAsync(GetAllResearchersRequest request, CancellationToken cancellationToken = default)
    {
        var query = new GetAllResearchersQuery(
            request.Page,
            request.PageSize,
            request.SearchTerm,
            request.IncludeVoiceSample,
            request.IgnoreIrrelevant);

        var result = await mediator.Send(query);

        return Ok(result);
    }
}
