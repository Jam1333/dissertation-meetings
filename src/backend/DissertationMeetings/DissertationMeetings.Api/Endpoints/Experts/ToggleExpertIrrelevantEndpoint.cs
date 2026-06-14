using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.Experts.Commands.ToggleIrrelevant;
using DissertationMeetings.Domain.Entities.Experts;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.Experts;

public class ToggleExpertIrrelevantRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class ToggleExpertIrrelevantEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<ToggleExpertIrrelevantRequest>
    .WithActionResult
{
    [HttpPut("/experts/{Id:guid}/toggle-irrelevant")]
    [Tags(nameof(Expert))]
    public override async Task<ActionResult> HandleAsync(ToggleExpertIrrelevantRequest request, CancellationToken cancellationToken = default)
    {
        var command = new ToggleExpertIrrelevantCommand(request.Id);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
