using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.Experts.Commands.UpdateContact;
using DissertationMeetings.Domain.Entities.Experts;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.Experts;

public record UpdateExpertContactRequestBody(
    string? PhoneNumber,
    string? Address);

public class UpdateExpertContactRequest
{
    [FromRoute]
    public Guid Id { get; init; }
    [FromBody]
    public UpdateExpertContactRequestBody Body { get; init; }
}

public class UpdateExpertContactEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<UpdateExpertContactRequest>
    .WithActionResult
{
    [HttpPut("/experts/{Id:guid}/contact")]
    [Tags(nameof(Expert))]
    public override async Task<ActionResult> HandleAsync(UpdateExpertContactRequest request, CancellationToken cancellationToken = default)
    {
        var command = new UpdateExpertContactCommand(
            request.Id,
            request.Body.PhoneNumber,
            request.Body.Address);

        var result = await mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
