using Ardalis.ApiEndpoints;
using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.ResearcherVoiceSamples.Models;
using DissertationMeetings.Application.ResearcherVoiceSamples.Queries.GetAll;
using DissertationMeetings.Domain.Entities.Researchers;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ResearcherVoiceSamples;

public class GetAllResearcherVoiceSamplesRequest
{
    [FromQuery]
    public int Page { get; init; }
    [FromQuery]
    public int PageSize { get; init; }
    [FromQuery]
    public Guid? ResearcherId { get; init; }
    [FromQuery]
    public bool IgnoreIrrelevant { get; init; }
}

public sealed class GetAllResearcherVoiceSamplesEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetAllResearcherVoiceSamplesRequest>
    .WithActionResult<PagedList<ResearcherVoiceSampleResponse>>
{
    [HttpGet("/researcher-voice-samples")]
    [Tags(nameof(ResearcherVoiceSample))]
    public override async Task<ActionResult<PagedList<ResearcherVoiceSampleResponse>>> HandleAsync(
        GetAllResearcherVoiceSamplesRequest request, 
        CancellationToken cancellationToken = default)
    {
        var query = new GetAllResearcherVoiceSamplesQuery(
            request.Page,
            request.PageSize,
            request.ResearcherId,
            request.IgnoreIrrelevant);

        var result = await mediator.Send(query);

        return Ok(result);
    }
}
