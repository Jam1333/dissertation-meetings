using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.DissertationMeetingResults.Models;
using DissertationMeetings.Application.DissertationMeetingResults.Queries.GetById;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.DissertationMeetingResults;

public record GetDissertationMeetingResultByIdRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class GetDissertationMeetingResultByIdEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetDissertationMeetingResultByIdRequest>
    .WithActionResult<DissertationMeetingResultResponse>
{
    [HttpGet("/dissertation-meeting-results/{Id:guid}")]
    [Tags(nameof(DissertationMeetingResult))]
    public override async Task<ActionResult<DissertationMeetingResultResponse>> HandleAsync(
        GetDissertationMeetingResultByIdRequest request, 
        CancellationToken cancellationToken = default)
    {
        var query = new GetDissertationMeetingResultByIdQuery(
            request.Id);

        var result = await mediator.Send(query);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
