using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.SpecialityScienceBranches.Commands.ToggleIrrelevant;
using DissertationMeetings.Domain.Entities.SpecialityScienceBranches;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.SpecialityScienceBranches;

public class ToggleSpecialityScienceBranchIrrelevantRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class ToggleSpecialityScienceBranchIrrelevantEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<ToggleSpecialityScienceBranchIrrelevantRequest>
    .WithActionResult
{
    [HttpPut("/speciality-science-branches/{Id:guid}/toggle-irrelevant")]
    [Tags(nameof(SpecialityScienceBranch))]
    public override async Task<ActionResult> HandleAsync(ToggleSpecialityScienceBranchIrrelevantRequest request, CancellationToken cancellationToken = default)
    {
        var command = new ToggleSpecialityScienceBranchIrrelevantCommand(request.Id);

        var result = await mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
