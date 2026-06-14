using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.Applicants.Queries.GetById;
using DissertationMeetings.Domain.Entities.Aspirants;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.Applicants;

public class GetApplicantByIdRequest
{
    [FromRoute]
    public Guid Id { get; init; }
    [FromQuery]
    public bool IncludeApplicantDocuments { get; init; }
}

public sealed class GetApplicantByIdEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetApplicantByIdRequest>
    .WithActionResult
{
    [HttpGet("/applicants/{Id:guid}")]
    [Tags(nameof(Applicant))]
    public override async Task<ActionResult> HandleAsync(GetApplicantByIdRequest request, CancellationToken cancellationToken = default)
    {
        var query = new GetApplicantByIdQuery(
            request.Id, 
            request.IncludeApplicantDocuments);

        var result = await mediator.Send(query);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
