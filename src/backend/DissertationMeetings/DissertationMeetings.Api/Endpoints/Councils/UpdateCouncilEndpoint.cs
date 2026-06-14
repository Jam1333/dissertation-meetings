using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.Councils.Commands.UpdateInformation;
using DissertationMeetings.Domain.Entities.Councils;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.Councils;

public record UpdateCouncilRequestBody(
    string Cipher,
    string Name,
    string Address);

public class UpdateCouncilRequest
{
    [FromRoute]
    public Guid Id { get; init; }
    [FromBody]
    public UpdateCouncilRequestBody Body { get; init; }
}

public sealed class UpdateCouncilEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<UpdateCouncilRequest>
    .WithActionResult
{
    [HttpPut("/councils/{Id:guid}")]
    [Tags(nameof(Council))]
    public override async Task<ActionResult> HandleAsync(UpdateCouncilRequest request, CancellationToken cancellationToken = default)
    {
        var command = new UpdateCouncilInformationCommand(
            request.Id,
            request.Body.Cipher,
            request.Body.Name,
            request.Body.Address);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
