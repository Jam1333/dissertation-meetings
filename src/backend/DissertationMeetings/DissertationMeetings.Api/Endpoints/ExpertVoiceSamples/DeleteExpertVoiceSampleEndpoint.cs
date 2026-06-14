using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.ExpertVoiceSamples.Commands.Delete;
using DissertationMeetings.Domain.Entities.Experts;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ExpertVoiceSamples;

public class DeleteExpertVoiceSampleRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class DeleteExpertVoiceSampleEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<DeleteExpertVoiceSampleRequest>
    .WithActionResult
{
    [HttpDelete("/expert-voice-samples/{Id:guid}")]
    [Tags(nameof(ExpertVoiceSample))]
    public override async Task<ActionResult> HandleAsync(DeleteExpertVoiceSampleRequest request, CancellationToken cancellationToken = default)
    {
        var command = new DeleteExpertVoiceSampleCommand(request.Id);

        var result = await mediator.Send(command);

        return result.IsSuccess ? NoContent() : result.ToProblemDetails();
    }
}
