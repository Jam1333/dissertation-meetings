using Ardalis.ApiEndpoints;
using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.ScientificSpecialities.Models;
using DissertationMeetings.Application.ScientificSpecialities.Queries.GetAll;
using DissertationMeetings.Domain.Entities.ScientificSpecialities;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ScientificSpecialities;

public class GetAllScientificSpecialitiesRequest
{
    [FromQuery]
    public int Page { get; init; }
    [FromQuery]
    public int PageSize { get; init; }
    [FromQuery]
    public string? SearchTerm { get; init; }
    [FromQuery]
    public Guid? ScientificSpecialitiesGroupId { get; init; }
    [FromQuery]
    public bool IncludeSpecialityScienceBranches { get; init; }
    [FromQuery]
    public bool IgnoreIrrelevant { get; init; }
}

public sealed class GetAllScientificSpecialitiesEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetAllScientificSpecialitiesRequest>
    .WithActionResult<PagedList<ScientificSpecialityResponse>>
{
    [HttpGet("/scientific-specialities")]
    [Tags(nameof(ScientificSpeciality))]
    public override async Task<ActionResult<PagedList<ScientificSpecialityResponse>>> HandleAsync(GetAllScientificSpecialitiesRequest request, CancellationToken cancellationToken = default)
    {
        var query = new GetAllScientificSpecialitiesQuery(
            request.Page,
            request.PageSize,
            request.SearchTerm,
            request.ScientificSpecialitiesGroupId,
            request.IncludeSpecialityScienceBranches,
            request.IgnoreIrrelevant);

        var result = await mediator.Send(query);

        return Ok(result);
    }
}
