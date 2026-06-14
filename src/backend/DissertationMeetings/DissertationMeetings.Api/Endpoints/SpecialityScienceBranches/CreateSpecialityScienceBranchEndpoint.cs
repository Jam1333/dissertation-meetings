using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.SpecialityScienceBranches.Commands.Create;
using DissertationMeetings.Domain.Entities.SpecialityScienceBranches;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.SpecialityScienceBranches;

public record CreateSpecialityScienceBranchRequest(
    Guid ScientificSpecialityId,
    Guid ScienceBranchId);

public sealed class CreateSpecialityScienceBranchEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<CreateSpecialityScienceBranchRequest>
    .WithActionResult<Guid>
{
    [HttpPost("/speciality-science-branches")]
    [Tags(nameof(SpecialityScienceBranch))]
    public override async Task<ActionResult<Guid>> HandleAsync([FromBody] CreateSpecialityScienceBranchRequest request, CancellationToken cancellationToken = default)
    {
        var command = new CreateSpecialityScienceBranchCommand(
            request.ScientificSpecialityId,
            request.ScienceBranchId);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
