using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.ResearcherVoiceSamples.Commands.Delete;
using DissertationMeetings.Domain.Entities.Researchers;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ResearcherVoiceSamples;

public class DeleteResearcherVoiceSampleRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class DeleteResearcherVoiceSampleEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<DeleteResearcherVoiceSampleRequest>
    .WithActionResult
{
    [HttpDelete("/researcher-voice-samples/{Id:guid}")]
    [Tags(nameof(ResearcherVoiceSample))]
    public override async Task<ActionResult> HandleAsync(DeleteResearcherVoiceSampleRequest request, CancellationToken cancellationToken = default)
    {
        var command = new DeleteResearcherVoiceSampleCommand(request.Id);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? NoContent() : result.ToProblemDetails();
    }
}
