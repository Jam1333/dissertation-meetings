using Ardalis.ApiEndpoints;
using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.Experts.Models;
using DissertationMeetings.Application.Experts.Queries.GetAll;
using DissertationMeetings.Domain.Entities.Experts;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.Experts;

public class GetAllExpertsRequest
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

public sealed class GetAllExpertsEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetAllExpertsRequest>
    .WithActionResult<PagedList<ExpertResponse>>
{
    [HttpGet("/experts")]
    [Tags(nameof(Expert))]
    public override async Task<ActionResult<PagedList<ExpertResponse>>> HandleAsync(GetAllExpertsRequest request, CancellationToken cancellationToken = default)
    {
        var query = new GetAllExpertsQuery(
            request.Page,
            request.PageSize,
            request.SearchTerm,
            request.IncludeVoiceSample,
            request.IgnoreIrrelevant);

        var result = await mediator.Send(query);

        return Ok(result);
    }
}
