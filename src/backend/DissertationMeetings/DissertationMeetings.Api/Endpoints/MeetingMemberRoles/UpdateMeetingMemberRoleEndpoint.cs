using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.MeetingMemberRoles.Commands.Update;
using DissertationMeetings.Domain.Entities.MeetingMemberRoles;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.MeetingMemberRoles;

public record UpdateMeetingMemberRoleRequestBody(string Name);

public class UpdateMeetingMemberRoleRequest
{
    [FromRoute]
    public Guid Id { get; init; }
    [FromBody]
    public UpdateMeetingMemberRoleRequestBody Body { get; init; }
}

public sealed class UpdateMeetingMemberRoleEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<UpdateMeetingMemberRoleRequest>
    .WithActionResult
{
    [HttpPut("/meeting-member-roles/{Id:guid}")]
    [Tags(nameof(MeetingMemberRole))]
    public override async Task<ActionResult> HandleAsync(
        UpdateMeetingMemberRoleRequest request, 
        CancellationToken cancellationToken = default)
    {
        var command = new UpdateMeetingMemberRoleCommand(
            request.Id,
            request.Body.Name);

        var result = await mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
