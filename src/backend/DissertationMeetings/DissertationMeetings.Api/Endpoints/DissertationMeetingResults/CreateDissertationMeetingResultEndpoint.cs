using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.DissertationMeetingResults.Commands.Create;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.DissertationMeetingResults;

public record CreateDissertationMeetingResultRequest(
    int PositiveVotes, 
    int NegativeVotes, 
    Guid DissertationMeetingId);

public sealed class CreateDissertationMeetingResultEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<CreateDissertationMeetingResultRequest>
    .WithActionResult<Guid>
{
    [HttpPost("/dissertation-meeting-results")]
    [Tags(nameof(DissertationMeetingResult))]
    public override async Task<ActionResult<Guid>> HandleAsync(
        [FromBody] CreateDissertationMeetingResultRequest request, 
        CancellationToken cancellationToken = default)
    {
        var command = new CreateDissertationMeetingResultCommand(
            request.PositiveVotes,
            request.NegativeVotes,
            request.DissertationMeetingId);

        var result = await mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
