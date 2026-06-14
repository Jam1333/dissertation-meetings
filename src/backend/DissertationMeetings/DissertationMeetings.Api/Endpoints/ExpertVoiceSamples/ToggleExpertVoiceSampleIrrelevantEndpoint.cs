using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.ExpertVoiceSamples.Commands.ToggleIrrelevant;
using DissertationMeetings.Domain.Entities.Experts;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ExpertVoiceSamples;

public class ToggleExpertVoiceSampleIrrelevantRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class ToggleExpertVoiceSampleIrrelevantEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<ToggleExpertVoiceSampleIrrelevantRequest>
    .WithActionResult
{
    [HttpPut("/expert-voice-samples/{Id:guid}/toggle-irrelevant")]
    [Tags(nameof(ExpertVoiceSample))]
    public override async Task<ActionResult> HandleAsync(ToggleExpertVoiceSampleIrrelevantRequest request, CancellationToken cancellationToken = default)
    {
        var command = new ToggleExpertVoiceSampleIrrelevantCommand(request.Id);

        var result = await mediator.Send(command);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
