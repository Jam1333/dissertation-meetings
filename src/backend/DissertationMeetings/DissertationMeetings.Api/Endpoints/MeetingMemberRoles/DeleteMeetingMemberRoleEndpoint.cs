using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.MeetingMemberRoles.Commands.Delete;
using DissertationMeetings.Domain.Entities.MeetingMemberRoles;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.MeetingMemberRoles;

public class DeleteMeetingMemberRoleRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class DeleteMeetingMemberRoleEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<DeleteMeetingMemberRoleRequest>
    .WithActionResult
{
    [HttpDelete("/meeting-member-roles/{Id:guid}")]
    [Tags(nameof(MeetingMemberRole))]
    public override async Task<ActionResult> HandleAsync(
        DeleteMeetingMemberRoleRequest request, 
        CancellationToken cancellationToken = default)
    {
        var command = new DeleteMeetingMemberRoleCommand(
            request.Id);

        var result = await mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess ? NoContent() : result.ToProblemDetails();
    }
}
