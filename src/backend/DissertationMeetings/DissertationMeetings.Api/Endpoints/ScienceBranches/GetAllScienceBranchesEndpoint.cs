using Ardalis.ApiEndpoints;
using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.ScienceBranches.Models;
using DissertationMeetings.Application.ScienceBranches.Queries.GetAll;
using DissertationMeetings.Domain.Entities.ScienceBranches;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ScienceBranches;

public class GetAllScienceBranchesRequest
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

public sealed class GetAllScienceBranchesEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetAllScienceBranchesRequest>
    .WithActionResult<PagedList<ScienceBranchResponse>>
{
    [HttpGet("/science-branches")]
    [Tags(nameof(ScienceBranch))]
    public override async Task<ActionResult<PagedList<ScienceBranchResponse>>> HandleAsync(GetAllScienceBranchesRequest request, CancellationToken cancellationToken = default)
    {
        var query = new GetAllScienceBranchesQuery(
            request.Page,
            request.PageSize,
            request.SearchTerm,
            request.IgnoreIrrelevant);

        var result = await mediator.Send(query);

        return Ok(result);
    }
}
