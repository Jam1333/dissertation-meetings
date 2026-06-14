using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.DissertationMeetings.Models;
using DissertationMeetings.Application.DissertationMeetings.Queries.GetById;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.DissertationMeetings;

public class GetDissertationMeetingByIdRequest
{
    [FromRoute]
    public Guid Id { get; init; }
    [FromQuery]
    public bool IncludeMembers { get; init; }
    [FromQuery]
    public bool IncludeDocuments { get; init; }
}

public sealed class GetDissertationMeetingByIdEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetDissertationMeetingByIdRequest>
    .WithActionResult<DissertationMeetingResponse>
{
    [HttpGet("/dissertation-meetings/{Id:guid}")]
    [Tags(nameof(DissertationMeeting))]
    public override async Task<ActionResult<DissertationMeetingResponse>> HandleAsync(
        GetDissertationMeetingByIdRequest request, 
        CancellationToken cancellationToken = default)
    {
        var query = new GetDissertationMeetingByIdQuery(
            request.Id,
            request.IncludeMembers,
            request.IncludeDocuments);

        var result = await mediator.Send(query);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
