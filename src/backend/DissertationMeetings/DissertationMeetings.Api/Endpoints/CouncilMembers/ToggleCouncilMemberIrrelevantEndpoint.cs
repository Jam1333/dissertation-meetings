using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.CouncilMembers.Commands.ToggleIrrelevant;
using DissertationMeetings.Domain.Entities.CouncilMembers;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.CouncilMembers;

public class ToggleCouncilMemberIrrelevantRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class ToggleCouncilMemberIrrelevantEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<ToggleCouncilMemberIrrelevantRequest>
    .WithActionResult
{
    [HttpPut("/council-members/{Id:guid}/toggle-irrelevant")]
    [Tags(nameof(CouncilMember))]
    public override async Task<ActionResult> HandleAsync(ToggleCouncilMemberIrrelevantRequest request, CancellationToken cancellationToken = default)
    {
        var command = new ToggleCouncilMemberIrrelevantCommand(request.Id);

        var result = await mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
