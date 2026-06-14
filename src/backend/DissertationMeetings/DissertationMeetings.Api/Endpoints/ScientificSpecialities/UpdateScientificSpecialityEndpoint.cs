using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.ScientificSpecialities.Commands.Update;
using DissertationMeetings.Domain.Entities.ScientificSpecialities;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ScientificSpecialities;

public record UpdateScientificSpecialityRequestBody(string Name);

public sealed class UpdateScientificSpecialityRequest
{
    [FromRoute]
    public Guid Id { get; init; }
    [FromBody]
    public UpdateScientificSpecialityRequestBody Body { get; init; }
}

public sealed class UpdateScientificSpecialityEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<UpdateScientificSpecialityRequest>
    .WithActionResult
{
    [HttpPut("/scientific-specialities/{Id:guid}")]
    [Tags(nameof(ScientificSpeciality))]
    public override async Task<ActionResult> HandleAsync(UpdateScientificSpecialityRequest request, CancellationToken cancellationToken = default)
    {
        var command = new UpdateScientificSpecialityCommand(
            request.Id,
            request.Body.Name);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
