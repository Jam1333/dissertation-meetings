using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.ScientificSpecialitiesGroups.Command.Create;
using DissertationMeetings.Domain.Entities.ScientificSpecialitiesGroups;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ScientificSpecialitiesGroups;

public record CreateScientificSpecialitiesGroupRequest(
    string Cipher,
    string Name,
    Guid ScienceFieldId);

public sealed class CreateScientificSpecialitiesGroupEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<CreateScientificSpecialitiesGroupRequest>
    .WithActionResult<Guid>
{
    [HttpPost("/scientific-specialities-groups")]
    [Tags(nameof(ScientificSpecialitiesGroup))]
    public override async Task<ActionResult<Guid>> HandleAsync(
        [FromBody]
        CreateScientificSpecialitiesGroupRequest request, 
        CancellationToken cancellationToken = default)
    {
        var command = new CreateScientificSpecialitiesGroupCommand(
            request.Cipher,
            request.Name,
            request.ScienceFieldId);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
