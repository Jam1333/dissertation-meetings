using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.ScientificSpecialitiesGroups.Command.ToggleIrrelevant;
using DissertationMeetings.Domain.Entities.ScientificSpecialitiesGroups;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ScientificSpecialitiesGroups;

public class ToggleScientificSpecialitiesGroupIrrelevantRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class ToggleScientificSpecialitiesGroupIrrelevantEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<ToggleScientificSpecialitiesGroupIrrelevantRequest>
    .WithActionResult
{
    [HttpPut("/scientific-specialities-groups/{Id:guid}/toggle-irrelevant")]
    [Tags(nameof(ScientificSpecialitiesGroup))]
    public override async Task<ActionResult> HandleAsync(ToggleScientificSpecialitiesGroupIrrelevantRequest request, CancellationToken cancellationToken = default)
    {
        var command = new ToggleScientificSpecialitiesGroupIrrelevantCommand(request.Id);

        var result = await mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
