using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.ScienceFields.Commands.ToggleIrrelevant;
using DissertationMeetings.Domain.Entities.ScienceFields;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ScienceFields;

public class ToggleScienceFieldIrrelevantRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class ToggleScienceFieldIrrelevantEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<ToggleScienceFieldIrrelevantRequest>
    .WithActionResult
{
    [HttpPut("/science-fields/{Id:guid}/toggle-irrelevant")]
    [Tags(nameof(ScienceField))]
    public override async Task<ActionResult> HandleAsync(ToggleScienceFieldIrrelevantRequest request, CancellationToken cancellationToken = default)
    {
        var command = new ToggleScienceFieldIrrelevantCommand(request.Id);

        var result = await mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
