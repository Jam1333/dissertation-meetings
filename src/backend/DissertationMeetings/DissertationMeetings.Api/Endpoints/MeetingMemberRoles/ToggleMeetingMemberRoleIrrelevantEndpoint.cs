using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.MeetingMemberRoles.Commands.ToggleIrrelevant;
using DissertationMeetings.Domain.Entities.MeetingMemberRoles;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.MeetingMemberRoles;

public class ToggleMeetingMemberRoleIrrelevantRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class ToggleMeetingMemberRoleIrrelevantEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<ToggleMeetingMemberRoleIrrelevantRequest>
    .WithActionResult
{
    [HttpPut("/meeting-member-roles/{Id:guid}/toggle-irrelevant")]
    [Tags(nameof(MeetingMemberRole))]
    public override async Task<ActionResult> HandleAsync(
        ToggleMeetingMemberRoleIrrelevantRequest request, 
        CancellationToken cancellationToken = default)
    {
        var command = new ToggleMeetingMemberRoleIrrelevantCommand(
            request.Id);

        var result = await mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
