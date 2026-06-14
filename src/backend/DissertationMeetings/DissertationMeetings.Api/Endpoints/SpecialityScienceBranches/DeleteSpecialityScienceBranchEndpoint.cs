using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.SpecialityScienceBranches.Commands.Delete;
using DissertationMeetings.Domain.Entities.SpecialityScienceBranches;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.SpecialityScienceBranches;

public sealed class DeleteSpecialityScienceBranchRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class DeleteSpecialityScienceBranchEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<DeleteSpecialityScienceBranchRequest>
    .WithActionResult
{
    [HttpDelete("/speciality-science-branches/{Id:guid}")]
    [Tags(nameof(SpecialityScienceBranch))]
    public override async Task<ActionResult> HandleAsync(DeleteSpecialityScienceBranchRequest request, CancellationToken cancellationToken = default)
    {
        var command = new DeleteSpecialityScienceBranchCommand(request.Id);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? NoContent() : result.ToProblemDetails();
    }
}
