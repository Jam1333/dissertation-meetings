using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.DissertationMeetings.Commands.ToggleIrrelevant;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.DissertationMeetings;

public class ToggleDissertationMeetingIrrelevantRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class ToggleDissertationMeetingIrrelevantEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<ToggleDissertationMeetingIrrelevantRequest>
    .WithActionResult
{
    [HttpPut("/dissertation-meetings/{Id:guid}/toggle-irrelevant")]
    [Tags(nameof(DissertationMeeting))]
    public override async Task<ActionResult> HandleAsync(ToggleDissertationMeetingIrrelevantRequest request, CancellationToken cancellationToken = default)
    {
        var command = new ToggleDissertationMeetingIrrelevantCommand(
            request.Id);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
