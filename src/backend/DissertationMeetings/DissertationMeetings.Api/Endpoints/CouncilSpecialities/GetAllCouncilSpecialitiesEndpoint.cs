using Ardalis.ApiEndpoints;
using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.CouncilSpecialities.Models;
using DissertationMeetings.Application.CouncilSpecialities.Queries.GetAll;
using DissertationMeetings.Domain.Entities.CouncilSpecialities;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.CouncilSpecialities;

public class GetAllCouncilSpecialitiesRequest
{
    [FromQuery]
    public int Page { get; init; }
    [FromQuery]
    public int PageSize { get; init; }
    [FromQuery]
    public Guid? CouncilId { get; init; }
    [FromQuery]
    public Guid? SpecialityScienceBranchId { get; init; }
    [FromQuery]
    public bool IgnoreIrrelevant { get; init; }
}

public sealed class GetAllCouncilSpecialitiesEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetAllCouncilSpecialitiesRequest>
    .WithActionResult<PagedList<CouncilSpecialityResponse>>
{
    [HttpGet("/council-specialities")]
    [Tags(nameof(CouncilSpeciality))]
    public override async Task<ActionResult<PagedList<CouncilSpecialityResponse>>> HandleAsync(
        GetAllCouncilSpecialitiesRequest request, 
        CancellationToken cancellationToken = default)
    {
        var query = new GetAllCouncilSpecialitiesQuery(
            request.Page,
            request.PageSize,
            request.CouncilId,
            request.SpecialityScienceBranchId,
            request.IgnoreIrrelevant);

        var result = await mediator.Send(query);

        return Ok(result);
    }
}
