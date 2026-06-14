using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.CouncilMemberRoles.Commands.ToggleIrrelevant;
using DissertationMeetings.Domain.Entities.CouncilMemberRoles;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.CouncilMemberRoles;

public class ToggleCouncilMemberRoleIrrelevantRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class ToggleCouncilMemberRoleIrrelevantEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<ToggleCouncilMemberRoleIrrelevantRequest>
    .WithActionResult
{
    [HttpPut("/council-member-roles/{Id:guid}/toggle-irrelevant")]
    [Tags(nameof(CouncilMemberRole))]
    public override async Task<ActionResult> HandleAsync(ToggleCouncilMemberRoleIrrelevantRequest request, CancellationToken cancellationToken = default)
    {
        var command = new ToggleCouncilMemberRoleIrrelevantCommand(request.Id);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
