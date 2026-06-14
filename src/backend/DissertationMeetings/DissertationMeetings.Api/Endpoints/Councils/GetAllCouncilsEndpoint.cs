using Ardalis.ApiEndpoints;
using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.Councils.Models;
using DissertationMeetings.Application.Councils.Queries.GetAll;
using DissertationMeetings.Domain.Entities.Councils;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.Councils;

public class GetAllCouncilsRequest
{
    [FromQuery]
    public int Page { get; init; }
    [FromQuery]
    public int PageSize { get; init; }
    [FromQuery]
    public string? SearchTerm { get; init; }
    [FromQuery]
    public bool IgnoreIrrelevant { get; init; }
}

public sealed class GetAllCouncilsEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetAllCouncilsRequest>
    .WithActionResult<PagedList<CouncilResponse>>
{
    [HttpGet("/councils")]
    [Tags(nameof(Council))]
    public override async Task<ActionResult<PagedList<CouncilResponse>>> HandleAsync(GetAllCouncilsRequest request, CancellationToken cancellationToken = default)
    {
        var query = new GetAllCouncilsQuery(
            request.Page,
            request.PageSize,
            request.SearchTerm,
            request.IgnoreIrrelevant);

        var result = await mediator.Send(query);

        return Ok(result);
    }
}
