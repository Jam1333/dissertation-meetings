using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.TranscriptJobs.Commands.ToggleIrrelevant;
using DissertationMeetings.Domain.Entities.TranscriptJobs;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.TranscriptJobs;

public class ToggleTranscriptJobIrrelevantRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class ToggleTranscriptJobIrrelevantEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<ToggleTranscriptJobIrrelevantRequest>
    .WithActionResult
{
    [HttpPut("/transcript-jobs/{Id:guid}/toggle-irrelevant")]
    [Tags(nameof(TranscriptJob))]
    public override async Task<ActionResult> HandleAsync(
        ToggleTranscriptJobIrrelevantRequest request, 
        CancellationToken cancellationToken = default)
    {
        var command = new ToggleTranscriptJobIrrelevantCommand(
            request.Id);

        var result = await mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
