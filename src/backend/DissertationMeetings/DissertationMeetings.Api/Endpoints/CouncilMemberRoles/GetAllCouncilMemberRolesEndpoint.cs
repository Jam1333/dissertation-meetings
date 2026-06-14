using Ardalis.ApiEndpoints;
using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.CouncilMemberRoles.Models;
using DissertationMeetings.Application.CouncilMemberRoles.Queries.GetAll;
using DissertationMeetings.Domain.Entities.CouncilMemberRoles;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.CouncilMemberRoles;

public class GetAllCouncilMemberRolesRequest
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

public sealed class GetAllCouncilMemberRolesEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetAllCouncilMemberRolesRequest>
    .WithActionResult<PagedList<CouncilMemberRoleResponse>>
{
    [HttpGet("/council-member-roles")]
    [Tags(nameof(CouncilMemberRole))]
    public override async Task<ActionResult<PagedList<CouncilMemberRoleResponse>>> HandleAsync(GetAllCouncilMemberRolesRequest request, CancellationToken cancellationToken = default)
    {
        var query = new GetAllCouncilMemberRolesQuery(
            request.Page,
            request.PageSize,
            request.SearchTerm,
            request.IgnoreIrrelevant);

        var result = await mediator.Send(query);

        return Ok(result);
    }
}
