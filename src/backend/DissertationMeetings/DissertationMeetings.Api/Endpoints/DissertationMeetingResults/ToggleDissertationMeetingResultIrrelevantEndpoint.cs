using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.DissertationMeetingResults.Commands.ToggleIrrelevant;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.DissertationMeetingResults;

public record ToggleDissertationMeetingResultIrrelevantRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class ToggleDissertationMeetingResultIrrelevantEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<ToggleDissertationMeetingResultIrrelevantRequest>
    .WithActionResult
{
    [HttpPut("/dissertation-meeting-results/{Id:guid}/toggle-irrelevant")]
    [Tags(nameof(DissertationMeetingResult))]
    public override async Task<ActionResult> HandleAsync(ToggleDissertationMeetingResultIrrelevantRequest request, CancellationToken cancellationToken = default)
    {
        var command = new ToggleDissertationMeetingResultIrrelevantCommand(
            request.Id);

        var result = await mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
