using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.SpecialityScienceBranches.Models;
using DissertationMeetings.Application.SpecialityScienceBranches.Queries.GetById;
using DissertationMeetings.Domain.Entities.SpecialityScienceBranches;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.SpecialityScienceBranches;

public class GetSpecialityScienceBranchByIdRequest
{
    [FromRoute]
    public Guid Id { get; init; }
    [FromQuery]
    public bool IncludeEntities { get; init; }
}

public sealed class GetSpecialityScienceBranchByIdEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetSpecialityScienceBranchByIdRequest>
    .WithActionResult<SpecialityScienceBranchResponse>
{
    [HttpGet("/speciality-science-branches/{Id:guid}")]
    [Tags(nameof(SpecialityScienceBranch))]
    public override async Task<ActionResult<SpecialityScienceBranchResponse>> HandleAsync(GetSpecialityScienceBranchByIdRequest request, CancellationToken cancellationToken = default)
    {
        var query = new GetSpecialityScienceBranchByIdQuery(
            request.Id,
            request.IncludeEntities);

        var result = await mediator.Send(query);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
