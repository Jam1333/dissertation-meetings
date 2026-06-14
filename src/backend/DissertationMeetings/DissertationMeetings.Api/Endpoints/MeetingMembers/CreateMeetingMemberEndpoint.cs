using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.MeetingMembers.Commands.Create;
using DissertationMeetings.Domain.Entities.MeetingMembers;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.MeetingMembers;

public record CreateMeetingMemberRequest(
    Guid DissertationMeetingId,
    Guid CouncilMemberId,
    Guid MeetingMemberRoleId,
    string ParticipationStatus,
    string PresenceStatus);

public sealed class CreateMeetingMemberEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<CreateMeetingMemberRequest>
    .WithActionResult<Guid>
{
    [HttpPost("/meeting-members")]
    [Tags(nameof(MeetingMember))]
    public override async Task<ActionResult<Guid>> HandleAsync(
        [FromBody] CreateMeetingMemberRequest request, 
        CancellationToken cancellationToken = default)
    {
        var command = new CreateMeetingMemberCommand(
            request.DissertationMeetingId,
            request.CouncilMemberId,
            request.MeetingMemberRoleId,
            request.ParticipationStatus,
            request.PresenceStatus);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
