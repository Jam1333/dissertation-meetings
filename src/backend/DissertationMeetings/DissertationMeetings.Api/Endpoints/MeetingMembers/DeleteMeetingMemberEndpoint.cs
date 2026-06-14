using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.MeetingMembers.Commands.Delete;
using DissertationMeetings.Domain.Entities.MeetingMembers;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.MeetingMembers;

public class DeleteMeetingMemberRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class DeleteMeetingMemberEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<DeleteMeetingMemberRequest>
    .WithActionResult
{
    [HttpDelete("/meeting-members/{Id:guid}")]
    [Tags(nameof(MeetingMember))]
    public override async Task<ActionResult> HandleAsync(
        DeleteMeetingMemberRequest request, 
        CancellationToken cancellationToken = default)
    {
        var command = new DeleteMeetingMemberCommand(
            request.Id);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? NoContent() : result.ToProblemDetails();
    }
}
