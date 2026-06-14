using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.ScienceBranches.Models;
using DissertationMeetings.Application.ScienceBranches.Queries.GetById;
using DissertationMeetings.Domain.Entities.ScienceBranches;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ScienceBranches;

public class GetScienceBranchByIdRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class GetScienceBranchByIdEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetScienceBranchByIdRequest>
    .WithActionResult<ScienceBranchResponse>
{
    [HttpGet("/science-branches/{Id:guid}")]
    [Tags(nameof(ScienceBranch))]
    public override async Task<ActionResult<ScienceBranchResponse>> HandleAsync(GetScienceBranchByIdRequest request, CancellationToken cancellationToken = default)
    {
        var query = new GetScienceBranchByIdQuery(request.Id);

        var result = await mediator.Send(query);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
