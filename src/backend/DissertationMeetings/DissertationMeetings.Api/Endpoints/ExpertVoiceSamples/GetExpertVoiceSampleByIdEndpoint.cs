using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.ExpertVoiceSamples.Models;
using DissertationMeetings.Application.ExpertVoiceSamples.Queries.GetById;
using DissertationMeetings.Domain.Entities.Experts;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ExpertVoiceSamples;

public class GetExpertVoiceSampleByIdRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class GetExpertVoiceSampleByIdEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetExpertVoiceSampleByIdRequest>
    .WithActionResult<ExpertVoiceSampleResponse>
{
    [HttpGet("/expert-voice-samples/{Id:guid}")]
    [Tags(nameof(ExpertVoiceSample))]
    public override async Task<ActionResult<ExpertVoiceSampleResponse>> HandleAsync(GetExpertVoiceSampleByIdRequest request, CancellationToken cancellationToken = default)
    {
        var query = new GetExpertVoiceSampleByIdQuery(request.Id);

        var result = await mediator.Send(query);

        return result.IsSuccess ? 
            Ok(result.Value) : 
            result.ToProblemDetails();
    }
}
