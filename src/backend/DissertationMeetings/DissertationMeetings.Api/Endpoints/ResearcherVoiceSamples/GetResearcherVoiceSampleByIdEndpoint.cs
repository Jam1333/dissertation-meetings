using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.ResearcherVoiceSamples.Models;
using DissertationMeetings.Application.ResearcherVoiceSamples.Queries.GetById;
using DissertationMeetings.Domain.Entities.Researchers;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ResearcherVoiceSamples;

public class GetResearcherVoiceSampleByIdRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class GetResearcherVoiceSampleByIdEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetResearcherVoiceSampleByIdRequest>
    .WithActionResult<ResearcherVoiceSampleResponse>
{
    [HttpGet("/researcher-voice-samples/{Id:guid}")]
    [Tags(nameof(ResearcherVoiceSample))]
    public override async Task<ActionResult<ResearcherVoiceSampleResponse>> HandleAsync(GetResearcherVoiceSampleByIdRequest request, CancellationToken cancellationToken = default)
    {
        var query = new GetResearcherVoiceSampleByIdQuery(
            request.Id);

        var result = await mediator.Send(query);

        return result.IsSuccess ? 
            Ok(result.Value) : 
            result.ToProblemDetails();
    }
}
