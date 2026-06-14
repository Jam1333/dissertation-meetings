using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.CouncilSpecialities.Commands.Create;
using DissertationMeetings.Domain.Entities.CouncilSpecialities;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.CouncilSpecialities;

public record CreateCouncilSpecialityRequest(
    Guid CouncilId,
    Guid SpecialityScienceBranchId);

public sealed class CreateCouncilSpecialityEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<CreateCouncilSpecialityRequest>
    .WithActionResult<Guid>
{
    [HttpPost("/council-specialities")]
    [Tags(nameof(CouncilSpeciality))]
    public override async Task<ActionResult<Guid>> HandleAsync(
        [FromBody] CreateCouncilSpecialityRequest request, 
        CancellationToken cancellationToken = default)
    {
        var command = new CreateCouncilSpecialityCommand(
            request.CouncilId,
            request.SpecialityScienceBranchId);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
