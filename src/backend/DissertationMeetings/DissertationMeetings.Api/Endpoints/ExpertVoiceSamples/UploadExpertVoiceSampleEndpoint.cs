using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.ExpertVoiceSamples.Commands.Create;
using DissertationMeetings.Domain.Entities.Experts;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ExpertVoiceSamples;

public record UploadExpertVoiceSampleRequest(Guid ExpertId, IFormFile File);

public sealed class UploadExpertVoiceSampleEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<UploadExpertVoiceSampleRequest>
    .WithActionResult<Guid>
{
    [HttpPost("/expert-voice-samples")]
    [Tags(nameof(ExpertVoiceSample))]
    public override async Task<ActionResult<Guid>> HandleAsync([FromForm] UploadExpertVoiceSampleRequest request, CancellationToken cancellationToken = default)
    {
        using var fileRequest = request.File.ToFileRequest();

        var command = new UploadExpertVoiceSampleCommand(
            request.ExpertId,
            fileRequest);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
