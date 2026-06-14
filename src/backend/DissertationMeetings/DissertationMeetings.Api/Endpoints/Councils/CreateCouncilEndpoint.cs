using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.Councils.Commands.Create;
using DissertationMeetings.Domain.Entities.Councils;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.Councils;

public record CreateCouncilRequest(
    string Cipher, 
    string Name, 
    string Address);

public sealed class CreateCouncilEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<CreateCouncilRequest>
    .WithActionResult<Guid>
{
    [HttpPost("/councils")]
    [Tags(nameof(Council))]
    public override async Task<ActionResult<Guid>> HandleAsync([FromBody] CreateCouncilRequest request, CancellationToken cancellationToken = default)
    {
        var command = new CreateCouncilCommand(
            request.Cipher,
            request.Name,
            request.Address);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
