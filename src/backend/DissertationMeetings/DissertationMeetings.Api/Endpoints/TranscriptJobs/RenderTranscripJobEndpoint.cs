using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.TranscriptJobs.Commands.Render;
using DissertationMeetings.Application.TranscriptJobs.Models;
using DissertationMeetings.Domain.Entities.TranscriptJobs;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.TranscriptJobs;

public record TranscriptJobSegmentRequest(
    string Speaker,
    string AssignedSpeaker,
    string? LlmSpeaker,
    double Similarity,
    bool IsReliable,
    bool HasContradiction,
    double Start,
    double End,
    string Text);

public record RenderTranscriptJobRequest(
    Guid DissertationMeetingId,
    IEnumerable<TranscriptJobSegmentRequest> TranscriptJobSegmentRequests,
    bool IsDebug = false);

public class RenderTranscripJobEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<RenderTranscriptJobRequest>
    .WithActionResult
{
    [HttpPost("/transcript-jobs/render")]
    [Tags(nameof(TranscriptJob))]
    public override async Task<ActionResult> HandleAsync(
        [FromBody] RenderTranscriptJobRequest request,
        CancellationToken cancellationToken = default)
    {
        var command = new RenderTranscriptJobCommand(
            request.DissertationMeetingId,
            request.TranscriptJobSegmentRequests.Select(
                tjs => new TranscriptJobSegment(
                    tjs.Speaker,
                    tjs.AssignedSpeaker,
                    tjs.LlmSpeaker,
                    tjs.Similarity,
                    tjs.IsReliable,
                    tjs.HasContradiction,
                    tjs.Start,
                    tjs.End,
                    tjs.Text)),
            request.IsDebug);

        var result = await mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess ? result.Value.ToFileContentResult() : result.ToProblemDetails();
    }
}
