using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.TranscriptJobs.Queries.GetTranscriptFileById;
using DissertationMeetings.Domain.Entities.TranscriptJobs;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.TranscriptJobs;

public class GetTranscriptJobTranscriptFileByIdRequest
{
    [FromRoute]
    public Guid Id { get; init; }
    [FromQuery]
    public bool IsDebug { get; init; }
}

public sealed class GetTranscriptJobTranscriptFileByIdEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetTranscriptJobTranscriptFileByIdRequest>
    .WithActionResult
{
    [HttpGet("/transcript-jobs/{Id:guid}/transcript-file")]
    [Tags(nameof(TranscriptJob))]
    public override async Task<ActionResult> HandleAsync(
        GetTranscriptJobTranscriptFileByIdRequest request, 
        CancellationToken cancellationToken = default)
    {
        var query = new GetTranscriptJobTranscriptFileQuery(
            request.Id,
            request.IsDebug);

        var result = await mediator.Send(
            query);

        return result.IsSuccess ? result.Value.ToFileContentResult() : result.ToProblemDetails();
    }
}
