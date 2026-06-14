using Ardalis.ApiEndpoints;
using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.ScienceFields.Models;
using DissertationMeetings.Application.ScienceFields.Queries.GetAll;
using DissertationMeetings.Domain.Entities.ScienceFields;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ScienceFields;

public class GetAllScienceFieldsRequest
{
    [FromQuery]
    public int Page { get; init; }
    [FromQuery] 
    public int PageSize { get; init; }
    [FromQuery] 
    public string? SearchTerm { get; init; }
    [FromQuery] 
    public bool IncludeScientificSpecialitiesGroups { get; init; }
    [FromQuery]
    public bool IgnoreIrrelevant { get; init; }
}

public sealed class GetAllScienceFieldsEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetAllScienceFieldsRequest>
    .WithActionResult<PagedList<ScienceFieldResponse>>
{
    [HttpGet("/science-fields")]
    [Tags(nameof(ScienceField))]
    public override async Task<ActionResult<PagedList<ScienceFieldResponse>>> HandleAsync(GetAllScienceFieldsRequest request, CancellationToken cancellationToken = default)
    {
        var query = new GetAllScienceFieldsQuery(
            request.Page,
            request.PageSize,
            request.SearchTerm,
            request.IncludeScientificSpecialitiesGroups,
            request.IgnoreIrrelevant);

        var result = await mediator.Send(
            query, 
            cancellationToken);

        return Ok(result);
    }
}
