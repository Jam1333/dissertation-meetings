using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.ScienceBranches.Commands.Delete;
using DissertationMeetings.Domain.Entities.ScienceBranches;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ScienceBranches;

public class DeleteScienceBranchRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class DeleteScienceBranchEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<DeleteScienceBranchRequest>
    .WithActionResult
{
    [HttpDelete("/science-branches/{Id:guid}")]
    [Tags(nameof(ScienceBranch))]
    public override async Task<ActionResult> HandleAsync(DeleteScienceBranchRequest request, CancellationToken cancellationToken = default)
    {
        var command = new DeleteScienceBranchCommand(request.Id);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? NoContent() : result.ToProblemDetails();
    }
}
