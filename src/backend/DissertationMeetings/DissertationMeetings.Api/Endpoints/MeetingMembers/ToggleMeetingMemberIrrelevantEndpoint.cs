using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.MeetingMembers.Commands.ToggleIrrelevant;
using DissertationMeetings.Domain.Entities.MeetingMembers;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.MeetingMembers;

public class ToggleMeetingMemberIrrelevantRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class ToggleMeetingMemberIrrelevantEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<ToggleMeetingMemberIrrelevantRequest>
    .WithActionResult
{
    [HttpPut("/meeting-members/{Id:guid}/toggle-irrelevant")]
    [Tags(nameof(MeetingMember))]
    public override async Task<ActionResult> HandleAsync(
        ToggleMeetingMemberIrrelevantRequest request, 
        CancellationToken cancellationToken = default)
    {
        var command = new ToggleMeetingMemberIrrelevantCommand(
            request.Id);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
