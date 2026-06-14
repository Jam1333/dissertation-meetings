using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.ScientificSpecialitiesGroups.Models;
using DissertationMeetings.Application.ScientificSpecialitiesGroups.Queries.GetById;
using DissertationMeetings.Domain.Entities.ScientificSpecialitiesGroups;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ScientificSpecialitiesGroups;

public class GetScientificSpecialitiesGroupByIdRequest
{
    [FromRoute]
    public Guid Id { get; init; }
    [FromQuery]
    public bool IncludeScientificSpecialities { get; init; }
}

public sealed class GetScientificSpecialitiesGroupByIdEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetScientificSpecialitiesGroupByIdRequest>
    .WithActionResult<ScientificSpecialitiesGroupResponse>
{
    [HttpGet("/scientific-specialities-groups/{Id:guid}")]
    [Tags(nameof(ScientificSpecialitiesGroup))]
    public override async Task<ActionResult<ScientificSpecialitiesGroupResponse>> HandleAsync(
        GetScientificSpecialitiesGroupByIdRequest request, 
        CancellationToken cancellationToken = default)
    {
        var query = new GetScientificSpecialitiesGroupByIdQuery(
            request.Id,
            request.IncludeScientificSpecialities);

        var result = await mediator.Send(query);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
