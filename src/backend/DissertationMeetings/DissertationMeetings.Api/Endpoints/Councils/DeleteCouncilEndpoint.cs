using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.Councils.Commands.Delete;
using DissertationMeetings.Domain.Entities.Councils;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.Councils;

public class DeleteCouncilRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class DeleteCouncilEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<DeleteCouncilRequest>
    .WithActionResult
{
    [HttpDelete("/councils/{Id:guid}")]
    [Tags(nameof(Council))]
    public override async Task<ActionResult> HandleAsync(DeleteCouncilRequest request, CancellationToken cancellationToken = default)
    {
        var command = new DeleteCouncilCommand(
            request.Id);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? NoContent() : result.ToProblemDetails();
    }
}
