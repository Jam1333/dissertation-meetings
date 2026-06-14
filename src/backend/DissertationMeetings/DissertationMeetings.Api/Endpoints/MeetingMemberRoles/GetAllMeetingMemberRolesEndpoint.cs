using Ardalis.ApiEndpoints;
using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.MeetingMemberRoles.Models;
using DissertationMeetings.Application.MeetingMemberRoles.Queries.GetAll;
using DissertationMeetings.Domain.Entities.MeetingMemberRoles;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.MeetingMemberRoles;

public class GetAllMeetingMemberRolesRequest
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

public sealed class GetAllMeetingMemberRolesEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetAllMeetingMemberRolesRequest>
    .WithActionResult<PagedList<MeetingMemberRoleResponse>>
{
    [HttpGet("/meeting-member-roles")]
    [Tags(nameof(MeetingMemberRole))]
    public override async Task<ActionResult<PagedList<MeetingMemberRoleResponse>>> HandleAsync(
        GetAllMeetingMemberRolesRequest request, 
        CancellationToken cancellationToken = default)
    {
        var query = new GetAllMeetingMemberRolesQuery(
            request.Page,
            request.PageSize,
            request.SearchTerm,
            request.IgnoreIrrelevant);

        var result = await mediator.Send(query);

        return Ok(result);
    }
}
