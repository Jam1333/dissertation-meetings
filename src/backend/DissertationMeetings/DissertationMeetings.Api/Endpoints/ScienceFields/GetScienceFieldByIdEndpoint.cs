using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.ScienceFields.Models;
using DissertationMeetings.Application.ScienceFields.Queries.GetById;
using DissertationMeetings.Domain.Entities.ScienceFields;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ScienceFields;

public class GetScienceFieldRequest
{
    [FromRoute]
    public Guid Id { get; init; }
    [FromQuery]
    public bool IncludeScientificSpecialitiesGroups { get; init; }
}

public sealed class GetScienceFieldByIdEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetScienceFieldRequest>
    .WithActionResult<ScienceFieldResponse>
{
    [HttpGet("/science-fields/{Id:guid}")]
    [Tags(nameof(ScienceField))]
    public override async Task<ActionResult<ScienceFieldResponse>> HandleAsync(GetScienceFieldRequest request, CancellationToken cancellationToken = default)
    {
        var query = new GetScienceFieldByIdQuery(
            request.Id,
            request.IncludeScientificSpecialitiesGroups);

        var result = await mediator.Send(
            query, 
            cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
