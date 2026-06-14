using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.ScientificSpecialities.Commands.ToggleIrrelevant;
using DissertationMeetings.Domain.Entities.ScientificSpecialities;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ScientificSpecialities;

public class ToggleScientificSpecialityIrrelevantRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class ToggleScientificSpecialityIrrelevantEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<ToggleScientificSpecialityIrrelevantRequest>
    .WithActionResult
{
    [HttpPut("/scientific-specialities/{Id:guid}/toggle-irrelevant")]
    [Tags(nameof(ScientificSpeciality))]
    public override async Task<ActionResult> HandleAsync(ToggleScientificSpecialityIrrelevantRequest request, CancellationToken cancellationToken = default)
    {
        var command = new ToggleScientificSpecialityIrrelevantCommand(request.Id);

        var result = await mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
