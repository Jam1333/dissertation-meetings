using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.TranscriptJobs.Commands.Create;
using DissertationMeetings.Domain.Entities.TranscriptJobs;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.TranscriptJobs;

public record CreateTranscriptJobRequest(
    IFormFile Audio,
    bool WithTextUpgrade,
    bool WithSpeakerAssignation,
    Guid DissertationMeetingId);

public sealed class CreateTranscriptJobEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<CreateTranscriptJobRequest>
    .WithActionResult<Guid>
{
    [HttpPost("/transcript-jobs")]
    [Tags(nameof(TranscriptJob))]
    public override async Task<ActionResult<Guid>> HandleAsync(
        [FromForm] CreateTranscriptJobRequest request, 
        CancellationToken cancellationToken = default)
    {
        using var audioFileRequest = request.Audio.ToFileRequest();

        var command = new CreateTranscriptJobCommand(
            audioFileRequest,
            request.WithTextUpgrade,
            request.WithSpeakerAssignation,
            request.DissertationMeetingId);

        var result = await mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess ? Accepted(result.Value) : result.ToProblemDetails();
    }
}
