using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.ResearcherVoiceSamples.Commands.ToggleIrrelevant;
using DissertationMeetings.Domain.Entities.Researchers;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ResearcherVoiceSamples;

public class ToggleResearcherVoiceSampleIrrelevantRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class ToggleResearcherVoiceSampleIrrelevantEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<ToggleResearcherVoiceSampleIrrelevantRequest>
    .WithActionResult
{
    [HttpPut("/researcher-voice-samples/{Id:guid}/toggle-irrelevant")]
    [Tags(nameof(ResearcherVoiceSample))]
    public override async Task<ActionResult> HandleAsync(ToggleResearcherVoiceSampleIrrelevantRequest request, CancellationToken cancellationToken = default)
    {
        var command = new ToggleResearcherVoiceSampleIrrelevantCommand(request.Id);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
