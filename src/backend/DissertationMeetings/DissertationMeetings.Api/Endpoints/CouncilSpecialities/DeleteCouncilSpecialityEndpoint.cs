using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.CouncilSpecialities.Commands.Delete;
using DissertationMeetings.Domain.Entities.CouncilSpecialities;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.CouncilSpecialities;

public class DeleteCouncilSpecialityRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class DeleteCouncilSpecialityEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<DeleteCouncilSpecialityRequest>
    .WithActionResult
{
    [HttpDelete("/council-specialities/{Id:guid}")]
    [Tags(nameof(CouncilSpeciality))]
    public override async Task<ActionResult> HandleAsync(DeleteCouncilSpecialityRequest request, CancellationToken cancellationToken = default)
    {
        var command = new DeleteCouncilSpecialityCommand(request.Id);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? NoContent() : result.ToProblemDetails();
    }
}
