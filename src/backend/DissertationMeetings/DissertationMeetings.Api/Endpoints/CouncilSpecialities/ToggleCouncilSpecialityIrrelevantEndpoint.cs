using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.CouncilSpecialities.Commands.ToggleIrrelevant;
using DissertationMeetings.Domain.Entities.CouncilSpecialities;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.CouncilSpecialities;

public class ToggleCouncilSpecialityIrrelevantRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class ToggleCouncilSpecialityIrrelevantEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<ToggleCouncilSpecialityIrrelevantRequest>
    .WithActionResult
{
    [HttpPut("/council-specialities/{Id:guid}/toggle-irrelevant")]
    [Tags(nameof(CouncilSpeciality))]
    public override async Task<ActionResult> HandleAsync(ToggleCouncilSpecialityIrrelevantRequest request, CancellationToken cancellationToken = default)
    {
        var command = new ToggleCouncilSpecialityIrrelevantCommand(request.Id);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
