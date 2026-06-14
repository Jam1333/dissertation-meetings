using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.Researchers.Commands.ToggleIrrelevant;
using DissertationMeetings.Domain.Entities.Researchers;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.Researchers;

public class ToggleResearcherIrrelevantRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class ToggleResearcherIrrelevantEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<ToggleResearcherIrrelevantRequest>
    .WithActionResult
{
    [HttpPut("/researchers/{Id:guid}/toggle-irrelevant")]
    [Tags(nameof(Researcher))]
    public override async Task<ActionResult> HandleAsync(ToggleResearcherIrrelevantRequest request, CancellationToken cancellationToken = default)
    {
        var command = new ToggleResearcherIrrelevantCommand(request.Id);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
