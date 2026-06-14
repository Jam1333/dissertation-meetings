using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.ScienceFields.Commands.Create;
using DissertationMeetings.Domain.Entities.ScienceFields;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ScienceFields;

public record CreateScienceFieldRequest(
    string Cipher,
    string Name);

public sealed class CreateScienceFieldEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<CreateScienceFieldRequest>
    .WithActionResult<Guid>
{
    [HttpPost("/science-fields")]
    [Tags(nameof(ScienceField))]
    public override async Task<ActionResult<Guid>> HandleAsync([FromBody] CreateScienceFieldRequest request, CancellationToken cancellationToken = default)
    {
        var command = new CreateScienceFieldCommand(
            request.Cipher,
            request.Name);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
