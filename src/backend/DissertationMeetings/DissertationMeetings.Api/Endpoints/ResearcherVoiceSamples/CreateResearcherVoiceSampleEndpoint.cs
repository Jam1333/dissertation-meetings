using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.ResearcherVoiceSamples.Commands.Create;
using DissertationMeetings.Domain.Entities.Researchers;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ResearcherVoiceSamples;

public record CreateResearcherVoiceSampleRequest(
    Guid ResearcherId,
    IFormFile File);

public sealed class CreateResearcherVoiceSampleEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<CreateResearcherVoiceSampleRequest>
    .WithActionResult<Guid>
{
    [HttpPost("/researcher-voice-samples")]
    [Tags(nameof(ResearcherVoiceSample))]
    public override async Task<ActionResult<Guid>> HandleAsync([FromForm] CreateResearcherVoiceSampleRequest request, CancellationToken cancellationToken = default)
    {
        using var fileRequest = request.File.ToFileRequest();

        var command = new CreateResearcherVoiceSampleCommand(
            request.ResearcherId,
            fileRequest);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
