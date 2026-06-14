using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.ScientificSpecialities.Commands.Create;
using DissertationMeetings.Domain.Entities.ScientificSpecialities;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ScientificSpecialities;

public record CreateScientificSpecialityRequest(
    string Cipher,
    string Name,
    Guid ScientificSpecialitiesGroupId);

public sealed class CreateScientificSpecialityEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<CreateScientificSpecialityRequest>
    .WithActionResult<Guid>
{
    [HttpPost("/scientific-specialities")]
    [Tags(nameof(ScientificSpeciality))]
    public override async Task<ActionResult<Guid>> HandleAsync([FromBody] CreateScientificSpecialityRequest request, CancellationToken cancellationToken = default)
    {
        var command = new CreateScientificSpecialityCommand(
            request.Cipher,
            request.Name,
            request.ScientificSpecialitiesGroupId);

        var result = await mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
