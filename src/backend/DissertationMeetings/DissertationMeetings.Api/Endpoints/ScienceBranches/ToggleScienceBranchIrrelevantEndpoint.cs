using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.ScienceBranches.Commands.ToggleIrrelevant;
using DissertationMeetings.Domain.Entities.ScienceBranches;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ScienceBranches;

public class ToggleScienceBranchIrrelevantRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class ToggleScienceBranchIrrelevantEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<ToggleScienceBranchIrrelevantRequest>
    .WithActionResult
{
    [HttpPut("/science-branches/{Id:guid}/toggle-irrelevant")]
    [Tags(nameof(ScienceBranch))]
    public override async Task<ActionResult> HandleAsync(ToggleScienceBranchIrrelevantRequest request, CancellationToken cancellationToken = default)
    {
        var command = new ToggleScienceBranchIrrelevantCommand(request.Id);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
