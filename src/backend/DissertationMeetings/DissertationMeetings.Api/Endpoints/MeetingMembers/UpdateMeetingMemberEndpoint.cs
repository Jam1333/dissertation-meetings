using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.MeetingMembers.Commands.Update;
using DissertationMeetings.Domain.Entities.MeetingMembers;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.MeetingMembers;

public record UpdateMeetingMemberRequestBody(
    string ParticipationStatus,
    string PresenceStatus);

public class UpdateMeetingMemberRequest
{
    [FromRoute]
    public Guid Id { get; init; }
    [FromBody]
    public UpdateMeetingMemberRequestBody Body { get; init; }
}

public sealed class UpdateMeetingMemberEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<UpdateMeetingMemberRequest>
    .WithActionResult
{
    [HttpPut("/meeting-members/{Id:guid}")]
    [Tags(nameof(MeetingMember))]
    public override async Task<ActionResult> HandleAsync(
        UpdateMeetingMemberRequest request, 
        CancellationToken cancellationToken = default)
    {
        var command = new UpdateMeetingMemberCommand(
            request.Id,
            request.Body.ParticipationStatus,
            request.Body.PresenceStatus);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
