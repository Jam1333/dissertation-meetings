using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.ScientificSpecialitiesGroups.Command.Delete;
using DissertationMeetings.Domain.Entities.ScientificSpecialitiesGroups;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ScientificSpecialitiesGroups;

public class DeleteScientificSpecialitiesGroupRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public class DeleteScientificSpecialitiesGroupEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<DeleteScientificSpecialitiesGroupRequest>
    .WithActionResult
{
    [HttpDelete("/scientific-specialities-groups/{Id:guid}")]
    [Tags(nameof(ScientificSpecialitiesGroup))]
    public override async Task<ActionResult> HandleAsync(DeleteScientificSpecialitiesGroupRequest request, CancellationToken cancellationToken = default)
    {
        var command = new DeleteScientificSpecialitiesGroupCommand(
            request.Id);

        var result = await mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess ? NoContent() : result.ToProblemDetails();
    }
}
