using Ardalis.ApiEndpoints;
using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.CouncilMembers.Models;
using DissertationMeetings.Application.CouncilMembers.Queries.GetAll;
using DissertationMeetings.Domain.Entities.CouncilMembers;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.CouncilMembers;

public class GetAllCouncilMembersRequest
{
    [FromQuery]
    public int Page { get; init; }
    [FromQuery]
    public int PageSize { get; init; }
    [FromQuery]
    public Guid? ExpertId { get; init; }
    [FromQuery]
    public Guid? CouncilId { get; init; }
    [FromQuery]
    public Guid? CouncilMemberRoleId { get; init; }
    [FromQuery]
    public bool IgnoreIrrelevant { get; init; }
}

public sealed class GetAllCouncilMembersEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetAllCouncilMembersRequest>
    .WithActionResult<PagedList<CouncilMemberResponse>>
{
    [HttpGet("/council-members")]
    [Tags(nameof(CouncilMember))]
    public override async Task<ActionResult<PagedList<CouncilMemberResponse>>> HandleAsync(GetAllCouncilMembersRequest request, CancellationToken cancellationToken = default)
    {
        var query = new GetAllCouncilMembersQuery(
            request.Page,
            request.PageSize,
            request.ExpertId,
            request.CouncilId,
            request.CouncilMemberRoleId,
            request.IgnoreIrrelevant);

        var result = await mediator.Send(query);

        return Ok(result);
    }
}
