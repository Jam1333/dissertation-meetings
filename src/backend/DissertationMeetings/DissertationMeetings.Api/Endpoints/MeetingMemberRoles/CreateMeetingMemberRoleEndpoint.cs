using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.MeetingMemberRoles.Commands.Create;
using DissertationMeetings.Domain.Entities.MeetingMemberRoles;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.MeetingMemberRoles;

public record CreateMeetingMemberRoleRequest(
    string Name);

public sealed class CreateMeetingMemberRoleEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<CreateMeetingMemberRoleRequest>
    .WithActionResult<Guid>
{
    [HttpPost("/meeting-member-roles")]
    [Tags(nameof(MeetingMemberRole))]
    public override async Task<ActionResult<Guid>> HandleAsync(
        [FromBody] CreateMeetingMemberRoleRequest request, 
        CancellationToken cancellationToken = default)
    {
        var command = new CreateMeetingMemberRoleCommand(
            request.Name);

        var result = await mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
