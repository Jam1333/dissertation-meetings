using Ardalis.ApiEndpoints;
using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.Applicants.Models;
using DissertationMeetings.Application.Applicants.Queries.GetAll;
using DissertationMeetings.Domain.Entities.Aspirants;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.Applicants;

public class GetAllApplicantsRequest
{
    [FromQuery]
    public int Page { get; init; }
    [FromQuery]
    public int PageSize { get; init; }
    [FromQuery]
    public string? SearchTerm { get; init; }
    [FromQuery]
    public Guid? ResearcherId { get; init; }
    [FromQuery]
    public bool IncludeApplicantDocuments { get; init; }
    [FromQuery]
    public bool IgnoreIrrelevant { get; init; }
}

public sealed class GetAllApplicantsEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetAllApplicantsRequest>
    .WithActionResult<PagedList<ApplicantResponse>>
{
    [HttpGet("/applicants")]
    [Tags(nameof(Applicant))]
    public override async Task<ActionResult<PagedList<ApplicantResponse>>> HandleAsync(GetAllApplicantsRequest request, CancellationToken cancellationToken = default)
    {
        var query = new GetAllApplicantsQuery(
            request.Page,
            request.PageSize,
            request.SearchTerm,
            request.ResearcherId,
            request.IncludeApplicantDocuments,
            request.IgnoreIrrelevant);

        var result = await mediator.Send(query);

        return Ok(result);
    }
}
