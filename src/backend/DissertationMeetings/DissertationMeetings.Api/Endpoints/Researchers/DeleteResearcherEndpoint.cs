using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.Researchers.Commands.Delete;
using DissertationMeetings.Domain.Entities.Researchers;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.Researchers;

public class DeleteResearcherRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class DeleteResearcherEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<DeleteResearcherRequest>
    .WithActionResult
{
    [HttpDelete("/researchers/{Id:guid}")]
    [Tags(nameof(Researcher))]
    public override async Task<ActionResult> HandleAsync(DeleteResearcherRequest request, CancellationToken cancellationToken = default)
    {
        var command = new DeleteResearcherCommand(request.Id);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? NoContent() : result.ToProblemDetails();
    }
}
