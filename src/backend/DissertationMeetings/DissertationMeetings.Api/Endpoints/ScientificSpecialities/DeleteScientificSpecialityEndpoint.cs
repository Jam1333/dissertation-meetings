using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.ScientificSpecialities.Commands.Delete;
using DissertationMeetings.Domain.Entities.ScientificSpecialities;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ScientificSpecialities;

public class DeleteScientificSpecialityRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class DeleteScientificSpecialityEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<DeleteScientificSpecialityRequest>
    .WithActionResult
{
    [HttpDelete("/scientific-specialities/{Id:guid}")]
    [Tags(nameof(ScientificSpeciality))]
    public override async Task<ActionResult> HandleAsync(DeleteScientificSpecialityRequest request, CancellationToken cancellationToken = default)
    {
        var command = new DeleteScientificSpecialityCommand(request.Id);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? NoContent() : result.ToProblemDetails();
    }
}
