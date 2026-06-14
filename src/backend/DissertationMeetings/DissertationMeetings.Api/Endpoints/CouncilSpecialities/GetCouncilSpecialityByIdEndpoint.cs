using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.CouncilSpecialities.Models;
using DissertationMeetings.Application.CouncilSpecialities.Queries.GetById;
using DissertationMeetings.Domain.Entities.CouncilSpecialities;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.CouncilSpecialities;

public class GetCouncilSpecialityByIdRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class GetCouncilSpecialityByIdEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetCouncilSpecialityByIdRequest>
    .WithActionResult<CouncilSpecialityResponse>
{
    [HttpGet("/council-specialities/{Id:guid}")]
    [Tags(nameof(CouncilSpeciality))]
    public override async Task<ActionResult<CouncilSpecialityResponse>> HandleAsync(
        GetCouncilSpecialityByIdRequest request, 
        CancellationToken cancellationToken = default)
    {
        var query = new GetCouncilSpecialityByIdQuery(request.Id);

        var result = await mediator.Send(query);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
