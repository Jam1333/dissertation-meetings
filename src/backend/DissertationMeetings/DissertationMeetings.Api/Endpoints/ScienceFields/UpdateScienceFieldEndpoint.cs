using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.ScienceFields.Commands.Update;
using DissertationMeetings.Domain.Entities.ScienceFields;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ScienceFields;

public class UpdateScienceFieldRequest
{
    public record UpdateScienceFieldRequestBody(
        string Name);

    [FromRoute]
    public Guid Id { get; init; }
    [FromBody]
    public required UpdateScienceFieldRequestBody Body { get; init; }
}

public sealed class UpdateScienceFieldEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<UpdateScienceFieldRequest>
    .WithActionResult
{
    [HttpPut("/science-fields/{Id:guid}")]
    [Tags(nameof(ScienceField))]
    public override async Task<ActionResult> HandleAsync(UpdateScienceFieldRequest request, CancellationToken cancellationToken = default)
    {
        var command = new UpdateScienceFieldCommand(
            request.Id,
            request.Body.Name);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
