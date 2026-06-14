using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.CouncilMemberRoles.Commands.Update;
using DissertationMeetings.Domain.Entities.CouncilMemberRoles;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.CouncilMemberRoles;

public record UpdateCouncilMemberRoleRequestBody(string Name);

public class UpdateCouncilMemberRoleRequest
{
    [FromRoute]
    public Guid Id { get; init; }
    [FromBody]
    public UpdateCouncilMemberRoleRequestBody Body { get; init; }
}

public sealed class UpdateCouncilMemberRoleEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<UpdateCouncilMemberRoleRequest>
    .WithActionResult
{
    [HttpPut("/council-member-roles/{Id:guid}")]
    [Tags(nameof(CouncilMemberRole))]
    public override async Task<ActionResult> HandleAsync(UpdateCouncilMemberRoleRequest request, CancellationToken cancellationToken = default)
    {
        var command = new UpdateCouncilMemberRoleCommand(
            request.Id, 
            request.Body.Name);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
