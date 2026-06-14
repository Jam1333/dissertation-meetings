using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.TranscriptJobs.Commands.Delete;
using DissertationMeetings.Domain.Entities.TranscriptJobs;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.TranscriptJobs;

public class DeleteTranscriptJobRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class DeleteTranscriptJobEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<DeleteTranscriptJobRequest>
    .WithActionResult
{
    [HttpDelete("/transcript-jobs/{Id:guid}")]
    [Tags(nameof(TranscriptJob))]
    public override async Task<ActionResult> HandleAsync(
        DeleteTranscriptJobRequest request, 
        CancellationToken cancellationToken = default)
    {
        var command = new DeleteTranscriptJobCommand(
            request.Id);

        var result = await mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess ? NoContent() : result.ToProblemDetails();
    }
}
