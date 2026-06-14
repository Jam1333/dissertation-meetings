using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.MeetingMembers.Models;
using DissertationMeetings.Application.MeetingMembers.Queries.GetAll;
using DissertationMeetings.Application.MeetingMembers.Queries.GetById;
using DissertationMeetings.Domain.Entities.MeetingMembers;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.MeetingMembers;

public class GetAllMeetingMembersRequest
{
    [FromQuery]
    public int Page { get; init; }
    [FromQuery]
    public int PageSize { get; init; }
    [FromQuery]
    public Guid? DissertationMeetingId { get; init; }
    [FromQuery]
    public Guid? CouncilMemberId { get; init; }
    [FromQuery]
    public Guid? MeetingMemberRoleId { get; init; }
    [FromQuery]
    public bool IgnoreIrrelevant { get; init; }
}

public sealed class GetAllMeetingMembersEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetAllMeetingMembersRequest>
    .WithActionResult<PagedList<MeetingMemberResponse>>
{
    [HttpGet("/meeting-members")]
    [Tags(nameof(MeetingMember))]
    public override async Task<ActionResult<PagedList<MeetingMemberResponse>>> HandleAsync(
        GetAllMeetingMembersRequest request, 
        CancellationToken cancellationToken = default)
    {
        var query = new GetAllMeetingMembersQuery(
            request.Page,
            request.PageSize,
            request.DissertationMeetingId,
            request.CouncilMemberId,
            request.MeetingMemberRoleId,
            request.IgnoreIrrelevant);

        var result = await mediator.Send(query);

        return Ok(result);
    }
}
