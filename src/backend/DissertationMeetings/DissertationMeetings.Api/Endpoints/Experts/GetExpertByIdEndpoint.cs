using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.Experts.Models;
using DissertationMeetings.Application.Experts.Queries.GetById;
using DissertationMeetings.Domain.Entities.Experts;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.Experts;

public class GetExpertByIdRequest
{
    [FromRoute]
    public Guid Id { get; init; }
    [FromQuery]
    public bool IncludeVoiceSample { get; init; }
}

public sealed class GetExpertByIdEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetExpertByIdRequest>
    .WithActionResult<ExpertResponse>
{
    [HttpGet("/experts/{Id:guid}")]
    [Tags(nameof(Expert))]
    public override async Task<ActionResult<ExpertResponse>> HandleAsync(GetExpertByIdRequest request, CancellationToken cancellationToken = default)
    {
        var query = new GetExpertByIdQuery(
            request.Id,
            request.IncludeVoiceSample);

        var result = await mediator.Send(query);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
