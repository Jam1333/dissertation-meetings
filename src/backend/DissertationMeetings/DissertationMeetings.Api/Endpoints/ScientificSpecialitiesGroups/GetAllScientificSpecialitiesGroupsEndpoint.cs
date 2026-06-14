using Ardalis.ApiEndpoints;
using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.ScientificSpecialitiesGroups.Models;
using DissertationMeetings.Application.ScientificSpecialitiesGroups.Queries.GetAll;
using DissertationMeetings.Domain.Entities.ScientificSpecialitiesGroups;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ScientificSpecialitiesGroups;

public class GetAllScientificSpecialitiesGroupsRequest
{
    [FromQuery]
    public int Page { get; init; }
    [FromQuery]
    public int PageSize { get; init; }
    [FromQuery]
    public string? SearchTerm { get; init; }
    [FromQuery]
    public Guid? ScienceFieldId { get; init; }
    [FromQuery]
    public bool IncludeScientificSpecialities { get; init; }
    [FromQuery]
    public bool IgnoreIrrelevant { get; init; }
}

public sealed class GetAllScientificSpecialitiesGroupsEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetAllScientificSpecialitiesGroupsRequest>
    .WithActionResult<PagedList<ScientificSpecialitiesGroupResponse>>
{
    [HttpGet("/scientific-specialities-groups")]
    [Tags(nameof(ScientificSpecialitiesGroup))]
    public override async Task<ActionResult<PagedList<ScientificSpecialitiesGroupResponse>>> HandleAsync(
        GetAllScientificSpecialitiesGroupsRequest request, 
        CancellationToken cancellationToken = default)
    {
        var query = new GetAllScientificSpecialitiesGroupsQuery(
            request.Page,
            request.PageSize,
            request.SearchTerm,
            request.ScienceFieldId,
            request.IncludeScientificSpecialities,
            request.IgnoreIrrelevant);

        var result = await mediator.Send(query);

        return Ok(result);
    }
}
