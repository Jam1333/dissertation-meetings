using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.CouncilMemberRoles.Models;
using DissertationMeetings.Application.CouncilMemberRoles.Queries.GetById;
using DissertationMeetings.Domain.Entities.CouncilMemberRoles;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.CouncilMemberRoles;

public class GetCouncilMemberRoleByIdRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class GetCouncilMemberRoleByIdEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetCouncilMemberRoleByIdRequest>
    .WithActionResult<CouncilMemberRoleResponse>
{
    [HttpGet("/council-member-roles/{Id:guid}")]
    [Tags(nameof(CouncilMemberRole))]
    public override async Task<ActionResult<CouncilMemberRoleResponse>> HandleAsync(GetCouncilMemberRoleByIdRequest request, CancellationToken cancellationToken = default)
    {
        var query = new GetCouncilMemberRoleByIdQuery(request.Id);

        var result = await mediator.Send(query);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
