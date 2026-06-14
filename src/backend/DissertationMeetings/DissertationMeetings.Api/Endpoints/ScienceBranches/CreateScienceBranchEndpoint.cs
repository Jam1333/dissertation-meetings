using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.ScienceBranches.Commands.Create;
using DissertationMeetings.Domain.Entities.ScienceBranches;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ScienceBranches;

public record CreateScienceBranchRequest(string Name);

public sealed class CreateScienceBranchEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<CreateScienceBranchRequest>
    .WithActionResult<Guid>
{
    [HttpPost("/science-branches")]
    [Tags(nameof(ScienceBranch))]
    public override async Task<ActionResult<Guid>> HandleAsync([FromBody] CreateScienceBranchRequest request, CancellationToken cancellationToken = default)
    {
        var command = new CreateScienceBranchCommand(request.Name);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
