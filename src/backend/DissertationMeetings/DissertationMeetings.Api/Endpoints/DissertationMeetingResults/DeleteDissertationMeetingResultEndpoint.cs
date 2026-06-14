using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.DissertationMeetingResults.Commands.Delete;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.DissertationMeetingResults;

public record DeleteDissertationMeetingResultRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class DeleteDissertationMeetingResultEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<DeleteDissertationMeetingResultRequest>
    .WithActionResult
{
    [HttpDelete("/dissertation-meeting-results/{Id:guid}")]
    [Tags(nameof(DissertationMeetingResult))]
    public override async Task<ActionResult> HandleAsync(DeleteDissertationMeetingResultRequest request, CancellationToken cancellationToken = default)
    {
        var command = new DeleteDissertationMeetingResultCommand(
            request.Id);

        var result = await mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess ? NoContent() : result.ToProblemDetails();
    }
}
