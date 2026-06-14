using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.MeetingMemberRoles.Models;
using DissertationMeetings.Application.MeetingMemberRoles.Queries.GetById;
using DissertationMeetings.Domain.Entities.MeetingMemberRoles;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.MeetingMemberRoles;

public class GetMeetingMemberRoleByIdRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class GetMeetingMemberRoleByIdEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetMeetingMemberRoleByIdRequest>
    .WithActionResult<MeetingMemberRoleResponse>
{
    [HttpGet("/meeting-member-roles/{Id:guid}")]
    [Tags(nameof(MeetingMemberRole))]
    public override async Task<ActionResult<MeetingMemberRoleResponse>> HandleAsync(
        GetMeetingMemberRoleByIdRequest request, 
        CancellationToken cancellationToken = default)
    {
        var query = new GetMeetingMemberRoleByIdQuery(
            request.Id);

        var result = await mediator.Send(query);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
