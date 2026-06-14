using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.Researchers.Models;
using DissertationMeetings.Application.Researchers.Queries.GetById;
using DissertationMeetings.Domain.Entities.Researchers;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.Researchers;

public class GetResearcherByIdRequest
{
    [FromRoute]
    public Guid Id { get; init; }
    [FromQuery]
    public bool IncludeVoiceSample { get; init; }
}

public sealed class GetResearcherByIdEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetResearcherByIdRequest>
    .WithActionResult<ResearcherResponse>
{
    [HttpGet("/researchers/{Id:guid}")]
    [Tags(nameof(Researcher))]
    public override async Task<ActionResult<ResearcherResponse>> HandleAsync(GetResearcherByIdRequest request, CancellationToken cancellationToken = default)
    {
        var query = new GetResearcherByIdQuery(
            request.Id, 
            request.IncludeVoiceSample);

        var result = await mediator.Send(query);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
