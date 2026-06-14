using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.ScientificSpecialitiesGroups.Command.Update;
using DissertationMeetings.Domain.Entities.ScientificSpecialitiesGroups;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ScientificSpecialitiesGroups;

public record UpdateScientificSpecialitiesGroupRequestBody(string Name);

public class UpdateScientificSpecialitiesGroupRequest
{
    [FromRoute]
    public Guid Id { get; init; }
    [FromBody]
    public UpdateScientificSpecialitiesGroupRequestBody Body { get; init; }
}

public sealed class UpdateScientificSpecialitiesGroupEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<UpdateScientificSpecialitiesGroupRequest>
    .WithActionResult
{
    [HttpPut("/scientific-specialities-groups/{Id:guid}")]
    [Tags(nameof(ScientificSpecialitiesGroup))]
    public override async Task<ActionResult> HandleAsync(UpdateScientificSpecialitiesGroupRequest request, CancellationToken cancellationToken = default)
    {
        var command = new UpdateScientificSpecialitiesGroupCommand(
            request.Id,
            request.Body.Name);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
