using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.CouncilMemberRoles.Commands.Delete;
using DissertationMeetings.Domain.Entities.CouncilMemberRoles;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.CouncilMemberRoles;

public class DeleteCouncilMemberRoleRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class DeleteCouncilMemberRoleEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<DeleteCouncilMemberRoleRequest>
    .WithActionResult
{
    [HttpDelete("/council-member-roles/{Id:guid}")]
    [Tags(nameof(CouncilMemberRole))]
    public override async Task<ActionResult> HandleAsync(DeleteCouncilMemberRoleRequest request, CancellationToken cancellationToken = default)
    {
        var command = new DeleteCouncilMemberRoleCommand(request.Id);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? NoContent() : result.ToProblemDetails();
    }
}
