using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.CouncilMembers.Commands.Create;
using DissertationMeetings.Domain.Entities.CouncilMembers;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.CouncilMembers;

public record CreateCouncilMemberRequest(
    Guid ExpertId,
    Guid CouncilId,
    Guid CouncilMemberRoleId);

public sealed class CreateCouncilMemberEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<CreateCouncilMemberRequest>
    .WithActionResult<Guid>
{
    [HttpPost("/council-members")]
    [Tags(nameof(CouncilMember))]
    public override async Task<ActionResult<Guid>> HandleAsync(
        [FromBody] CreateCouncilMemberRequest request, 
        CancellationToken cancellationToken = default)
    {
        var command = new CreateCouncilMemberCommand(
            request.ExpertId,
            request.CouncilId,
            request.CouncilMemberRoleId);

        var result = await mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
