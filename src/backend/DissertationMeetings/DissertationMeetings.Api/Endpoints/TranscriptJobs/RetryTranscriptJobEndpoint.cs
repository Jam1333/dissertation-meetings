using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.TranscriptJobs.Commands.Retry;
using DissertationMeetings.Domain.Entities.TranscriptJobs;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.TranscriptJobs;

public class RetryTranscriptJobRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class RetryTranscriptJobEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<RetryTranscriptJobRequest>
    .WithActionResult
{
    [HttpPost("/transcript-jobs/{Id:guid}/retry")]
    [Tags(nameof(TranscriptJob))]
    public override async Task<ActionResult> HandleAsync(
        RetryTranscriptJobRequest request, 
        CancellationToken cancellationToken = default)
    {
        var command = new RetryTranscriptJobCommand(
            request.Id);

        var result = await mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess ? Accepted() : result.ToProblemDetails();
    }
}
