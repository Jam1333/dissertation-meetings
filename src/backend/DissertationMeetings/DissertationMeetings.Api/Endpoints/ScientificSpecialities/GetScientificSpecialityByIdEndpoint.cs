using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.ScientificSpecialities.Models;
using DissertationMeetings.Application.ScientificSpecialities.Queries.GetById;
using DissertationMeetings.Domain.Entities.ScientificSpecialities;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ScientificSpecialities;

public class GetScientificSpecialityByIdRequest 
{
    [FromRoute]
    public Guid Id { get; init; }
    [FromQuery]
    public bool IncludeSpecialityScienceBranches { get; init; }
}

public sealed class GetScientificSpecialityByIdEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetScientificSpecialityByIdRequest>
    .WithActionResult<ScientificSpecialityResponse>
{
    [HttpGet("/scientific-specialities/{Id:guid}")]
    [Tags(nameof(ScientificSpeciality))]
    public override async Task<ActionResult<ScientificSpecialityResponse>> HandleAsync(GetScientificSpecialityByIdRequest request, CancellationToken cancellationToken = default)
    {
        var query = new GetScientificSpecialityByIdQuery(
            request.Id, 
            request.IncludeSpecialityScienceBranches);

        var result = await mediator.Send(query);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
