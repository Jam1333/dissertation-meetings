using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.Researchers.Commands.UpdateContact;
using DissertationMeetings.Domain.Entities.Researchers;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.Researchers;

public record UpdateResearcherContactRequestBody(
    string? PhoneNumber,
    string? Address);

public class UpdateResearcherContactRequest
{
    [FromRoute]
    public Guid Id { get; init; }
    [FromBody]
    public UpdateResearcherContactRequestBody Body { get; init; }
}

public sealed class UpdateResearcherContactEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<UpdateResearcherContactRequest>
    .WithActionResult
{
    [HttpPut("/researchers/{Id:guid}/contact")]
    [Tags(nameof(Researcher))]
    public override async Task<ActionResult> HandleAsync(UpdateResearcherContactRequest request, CancellationToken cancellationToken = default)
    {
        var command = new UpdateResearcherContactCommand(
            request.Id,
            request.Body.PhoneNumber,
            request.Body.Address);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
