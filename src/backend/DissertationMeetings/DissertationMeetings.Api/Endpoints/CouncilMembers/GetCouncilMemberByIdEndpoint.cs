using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.CouncilMembers.Models;
using DissertationMeetings.Application.CouncilMembers.Queries.GetById;
using DissertationMeetings.Domain.Entities.CouncilMembers;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.CouncilMembers;

public class GetCouncilMemberByIdRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class GetCouncilMemberByIdEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetCouncilMemberByIdRequest>
    .WithActionResult<CouncilMemberResponse>
{
    [HttpGet("/council-members/{Id:guid}")]
    [Tags(nameof(CouncilMember))]
    public override async Task<ActionResult<CouncilMemberResponse>> HandleAsync(GetCouncilMemberByIdRequest request, CancellationToken cancellationToken = default)
    {
        var query = new GetCouncilMemberByIdQuery(request.Id);

        var result = await mediator.Send(query);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
