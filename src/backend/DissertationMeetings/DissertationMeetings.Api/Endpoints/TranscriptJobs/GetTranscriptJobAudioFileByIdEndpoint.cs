using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.TranscriptJobs.Queries.GetAudioFileById;
using DissertationMeetings.Domain.Entities.TranscriptJobs;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.TranscriptJobs;

public class GetTranscriptJobAudioFileByIdRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class GetTranscriptJobAudioFileByIdEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetTranscriptJobAudioFileByIdRequest>
    .WithActionResult
{
    [HttpGet("/transcript-jobs/{Id:guid}/audio-file")]
    [Tags(nameof(TranscriptJob))]
    public override async Task<ActionResult> HandleAsync(
        GetTranscriptJobAudioFileByIdRequest request, 
        CancellationToken cancellationToken = default)
    {
        var query = new GetTranscriptJobAudioFileQuery(
            request.Id);

        var result = await mediator.Send(
            query);

        return result.IsSuccess ? result.Value.ToFileContentResult() : result.ToProblemDetails();
    }
}
