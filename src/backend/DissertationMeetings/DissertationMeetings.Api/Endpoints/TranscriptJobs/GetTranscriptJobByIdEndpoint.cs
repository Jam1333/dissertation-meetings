using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.TranscriptJobs.Models;
using DissertationMeetings.Application.TranscriptJobs.Queries.GetById;
using DissertationMeetings.Domain.Entities.TranscriptJobs;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.TranscriptJobs;

public class GetTranscriptJobByIdRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class GetTranscriptJobByIdEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetTranscriptJobByIdRequest>
    .WithActionResult<TranscriptJobResponse>
{
    [HttpGet("/transcript-jobs/{Id:guid}")]
    [Tags(nameof(TranscriptJob))]
    public override async Task<ActionResult<TranscriptJobResponse>> HandleAsync(
        GetTranscriptJobByIdRequest request, 
        CancellationToken cancellationToken = default)
    {
        var query = new GetTranscriptJobByIdQuery(
            request.Id);

        var result = await mediator.Send(
            query);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
