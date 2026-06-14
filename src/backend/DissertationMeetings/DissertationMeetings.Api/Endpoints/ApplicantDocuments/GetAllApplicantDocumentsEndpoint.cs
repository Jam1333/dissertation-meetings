using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.ApplicantDocuments.Models;
using DissertationMeetings.Application.ApplicantDocuments.Queries.GetAll;
using DissertationMeetings.Domain.Entities.Applicants;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ApplicantDocuments;

public class GetAllApplicantDocumentRequest
{
    [FromQuery]
    public int Page { get; init; }
    [FromQuery]
    public int PageSize { get; init; }
    [FromQuery]
    public string? SearchTerm { get; init; }
    [FromQuery]
    public Guid? ApplicantId { get; init; }
    [FromQuery]
    public bool IgnoreIrrelevant { get; init; }
}

public sealed class GetAllApplicantDocumentEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetAllApplicantDocumentRequest>
    .WithActionResult<PagedList<ApplicantDocumentResponse>>
{
    [HttpGet("/applicant-documents")]
    [Tags(nameof(ApplicantDocument))]
    public override async Task<ActionResult<PagedList<ApplicantDocumentResponse>>> HandleAsync(
        GetAllApplicantDocumentRequest request, 
        CancellationToken cancellationToken = default)
    {
        var query = new GetAllApplicantDocumentsQuery(
            request.Page,
            request.PageSize,
            request.SearchTerm,
            request.ApplicantId,
            request.IgnoreIrrelevant);

        var result = await mediator.Send(query);

        return Ok(result);
    }
}
