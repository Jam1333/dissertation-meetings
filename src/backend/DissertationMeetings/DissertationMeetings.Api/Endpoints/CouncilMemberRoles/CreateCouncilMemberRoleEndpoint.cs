using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.CouncilMemberRoles.Commands.Create;
using DissertationMeetings.Domain.Entities.CouncilMemberRoles;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.CouncilMemberRoles;

public record CreateCouncilMemberRoleRequest(string Name);

public sealed class CreateCouncilMemberRoleEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<CreateCouncilMemberRoleRequest>
    .WithActionResult<Guid>
{
    [HttpPost("/council-member-roles")]
    [Tags(nameof(CouncilMemberRole))]
    public override async Task<ActionResult<Guid>> HandleAsync(
        [FromBody] CreateCouncilMemberRoleRequest request, 
        CancellationToken cancellationToken = default)
    {
        var command = new CreateCouncilMemberRoleCommand(request.Name);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
