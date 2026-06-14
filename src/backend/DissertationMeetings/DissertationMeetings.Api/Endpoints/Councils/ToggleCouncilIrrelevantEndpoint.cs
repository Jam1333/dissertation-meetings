using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.Councils.Commands.ToggleIrrelevant;
using DissertationMeetings.Domain.Entities.Councils;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.Councils;

public class ToggleCouncilIrrelevantRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class ToggleCouncilIrrelevantEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<ToggleCouncilIrrelevantRequest>
    .WithActionResult
{
    [HttpPut("/councils/{Id:guid}/toggle-irrelevant")]
    [Tags(nameof(Council))]
    public override async Task<ActionResult> HandleAsync(ToggleCouncilIrrelevantRequest request, CancellationToken cancellationToken = default)
    {
        var command = new ToggleCouncilIrrelevantCommand(request.Id);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
