using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.Councils.Models;
using DissertationMeetings.Application.Councils.Queries.GetById;
using DissertationMeetings.Domain.Entities.Councils;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.Councils;

public class GetCouncilByIdRequest
{
    [FromRoute]
    public Guid Id { get; init; }
    [FromQuery]
    public bool IncludeMembers { get; init; }
    [FromQuery]
    public bool IncludeSpecialities { get; init; }
}

public sealed class GetCouncilByIdEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetCouncilByIdRequest>
    .WithActionResult<CouncilResponse>
{
    [HttpGet("/councils/{Id:guid}")]
    [Tags(nameof(Council))]
    public override async Task<ActionResult<CouncilResponse>> HandleAsync(GetCouncilByIdRequest request, CancellationToken cancellationToken = default)
    {
        var query = new GetCouncilByIdQuery(
            request.Id,
            request.IncludeMembers,
            request.IncludeSpecialities);

        var result = await mediator.Send(query);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
