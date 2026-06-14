using Ardalis.ApiEndpoints;
using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.SpecialityScienceBranches.Models;
using DissertationMeetings.Application.SpecialityScienceBranches.Queries.GetAll;
using DissertationMeetings.Domain.Entities.SpecialityScienceBranches;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.SpecialityScienceBranches;

public class GetAllSpecialityScienceBranchesRequest
{
    [FromQuery]
    public int Page { get; init; }
    [FromQuery]
    public int PageSize { get; init; }
    [FromQuery]
    public Guid? ScientificSpecialityId { get; init; }
    [FromQuery]
    public Guid? ScienceBranchId { get; init; }
    [FromQuery]
    public bool IncludeEntities { get; init; }
    [FromQuery]
    public bool IgnoreIrrelevant { get; init; }
}

public sealed class GetAllSpecialityScienceBranchesEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetAllSpecialityScienceBranchesRequest>
    .WithActionResult<PagedList<SpecialityScienceBranchResponse>>
{
    [HttpGet("/speciality-science-branches")]
    [Tags(nameof(SpecialityScienceBranch))]
    public override async Task<ActionResult<PagedList<SpecialityScienceBranchResponse>>> HandleAsync(GetAllSpecialityScienceBranchesRequest request, CancellationToken cancellationToken = default)
    {
        var query = new GetAllSpecialityScienceBranchesQuery(
            request.Page,
            request.PageSize,
            request.ScientificSpecialityId,
            request.ScienceBranchId,
            request.IncludeEntities,
            request.IgnoreIrrelevant);

        var result = await mediator.Send(query);

        return Ok(result);
    }
}
