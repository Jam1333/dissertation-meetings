using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.DissertationMeetingResults.Commands.Update;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.DissertationMeetingResults;

public record UpdateDissertationMeetingResultRequestBody(
    int PositiveVotes, 
    int NegativeVotes);

public record UpdateDissertationMeetingResultRequest
{
    [FromRoute]
    public Guid Id { get; init; }
    [FromBody]
    public UpdateDissertationMeetingResultRequestBody Body { get; init; }
}

public sealed class UpdateDissertationMeetingResultEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<UpdateDissertationMeetingResultRequest>
    .WithActionResult
{
    [HttpPut("/dissertation-meeting-results/{Id:guid}")]
    [Tags(nameof(DissertationMeetingResult))]
    public override async Task<ActionResult> HandleAsync(UpdateDissertationMeetingResultRequest request, CancellationToken cancellationToken = default)
    {
        var command = new UpdateDissertationMeetingResultCommand(
            request.Id,
            request.Body.PositiveVotes,
            request.Body.NegativeVotes);

        var result = await mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
