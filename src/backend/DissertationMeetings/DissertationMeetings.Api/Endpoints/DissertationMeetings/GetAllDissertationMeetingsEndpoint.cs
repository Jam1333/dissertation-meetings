using Ardalis.ApiEndpoints;
using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.DissertationMeetings.Models;
using DissertationMeetings.Application.DissertationMeetings.Queries.GetAll;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.DissertationMeetings;

public class GetAllDissertationMeetingsRequest
{
    [FromQuery]
    public int Page { get; init; }
    [FromQuery]
    public int PageSize { get; init; }
    [FromQuery]
    public string? SearchTerm { get; init; }
    [FromQuery]
    public Guid? ApplicantId { get; init; }
    [FromQuery]
    public Guid? CouncilSpecialityId { get; init; }
    [FromQuery]
    public Guid? CouncilId { get; init; }
    [FromQuery]
    public bool IncludeMembers { get; init; }
    [FromQuery]
    public DateTime? StartDateTime { get; init; }
    [FromQuery]
    public DateTime? EndDateTime { get; init; }
    [FromQuery]
    public bool IgnoreIrrelevant { get; init; }
}

public sealed class GetAllDissertationMeetingsEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetAllDissertationMeetingsRequest>
    .WithActionResult<PagedList<DissertationMeetingResponse>>
{
    [HttpGet("/dissertation-meetings")]
    [Tags(nameof(DissertationMeeting))]
    public override async Task<ActionResult<PagedList<DissertationMeetingResponse>>> HandleAsync(
        GetAllDissertationMeetingsRequest request, 
        CancellationToken cancellationToken = default)
    {
        var query = new GetAllDissertationMeetingsQuery(
            request.Page,
            request.PageSize,
            request.SearchTerm,
            request.ApplicantId,
            request.CouncilSpecialityId,
            request.CouncilId,
            request.IncludeMembers,
            request.StartDateTime,
            request.EndDateTime,
            request.IgnoreIrrelevant);

        var result = await mediator.Send(query);

        return Ok(result);
    }
}
