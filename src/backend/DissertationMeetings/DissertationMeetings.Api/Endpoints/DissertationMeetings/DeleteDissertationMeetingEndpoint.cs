using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.DissertationMeetings.Commands.Delete;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.DissertationMeetings;

public class DeleteDissertationMeetingRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class DeleteDissertationMeetingEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<DeleteDissertationMeetingRequest>
    .WithActionResult
{
    [HttpDelete("/dissertation-meetings/{Id:guid}")]
    [Tags(nameof(DissertationMeeting))]
    public override async Task<ActionResult> HandleAsync(DeleteDissertationMeetingRequest request, CancellationToken cancellationToken = default)
    {
        var command = new DeleteDissertationMeetingCommand(
            request.Id);

        var result = await mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
