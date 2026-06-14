using Ardalis.ApiEndpoints;
using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.ExpertVoiceSamples.Models;
using DissertationMeetings.Application.ExpertVoiceSamples.Queries.GetAll;
using DissertationMeetings.Domain.Entities.Experts;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ExpertVoiceSamples;

public class GetAllExpertVoiceSamplesRequest
{
    [FromQuery]
    public int Page { get; init; }
    [FromQuery]
    public int PageSize { get; init; }
    [FromQuery]
    public Guid? ExpertId { get; init; }
    [FromQuery]
    public bool IgnoreIrrelevant { get; init; }
}

public sealed class GetAllExpertVoiceSamplesEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetAllExpertVoiceSamplesRequest>
    .WithActionResult<PagedList<ExpertVoiceSampleResponse>>
{
    [HttpGet("/expert-voice-samples")]
    [Tags(nameof(ExpertVoiceSample))]
    public override async Task<ActionResult<PagedList<ExpertVoiceSampleResponse>>> HandleAsync(GetAllExpertVoiceSamplesRequest request, CancellationToken cancellationToken = default)
    {
        var query = new GetAllExpertVoiceSamplesQuery(
            request.Page,
            request.PageSize,
            request.ExpertId,
            request.IgnoreIrrelevant);

        var result = await mediator.Send(query);

        return Ok(result);
    }
}
