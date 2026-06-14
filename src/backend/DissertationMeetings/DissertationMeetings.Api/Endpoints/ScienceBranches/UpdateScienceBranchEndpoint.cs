using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.ScienceBranches.Commands.Update;
using DissertationMeetings.Domain.Entities.ScienceBranches;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ScienceBranches;

public record UpdateScienceBranchRequestBody(string Name);

public class UpdateScienceBranchRequest
{
    [FromRoute]
    public Guid Id { get; init; }
    [FromBody]
    public UpdateScienceBranchRequestBody Body { get; init; }
}

public sealed class UpdateScienceBranchEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<UpdateScienceBranchRequest>
    .WithActionResult
{
    [HttpPut("/science-branches/{Id:guid}")]
    [Tags(nameof(ScienceBranch))]
    public override async Task<ActionResult> HandleAsync(UpdateScienceBranchRequest request, CancellationToken cancellationToken = default)
    {
        var command = new UpdateScienceBranchCommand(
            request.Id,
            request.Body.Name);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
