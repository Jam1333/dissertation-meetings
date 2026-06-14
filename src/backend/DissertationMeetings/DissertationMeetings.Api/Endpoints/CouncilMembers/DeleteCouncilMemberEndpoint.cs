using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.CouncilMembers.Commands.Delete;
using DissertationMeetings.Domain.Entities.CouncilMembers;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.CouncilMembers;

public class DeleteCouncilMemberRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class DeleteCouncilMemberEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<DeleteCouncilMemberRequest>
    .WithActionResult
{
    [HttpDelete("/council-members/{Id:guid}")]
    [Tags(nameof(CouncilMember))]
    public override async Task<ActionResult> HandleAsync(DeleteCouncilMemberRequest request, CancellationToken cancellationToken = default)
    {
        var command = new DeleteCouncilMemberCommand(request.Id);

        var result = await mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess ? NoContent() : result.ToProblemDetails();
    }
}
