using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.Experts.Commands.Delete;
using DissertationMeetings.Domain.Entities.Experts;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.Experts;

public class DeleteExpertRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class DeleteExpertEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<DeleteExpertRequest>
    .WithActionResult
{
    [HttpDelete("/experts/{Id:guid}")]
    [Tags(nameof(Expert))]
    public override async Task<ActionResult> HandleAsync(DeleteExpertRequest request, CancellationToken cancellationToken = default)
    {
        var command = new DeleteExpertCommand(request.Id);

        var result = await mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess ? NoContent() : result.ToProblemDetails();
    }
}
