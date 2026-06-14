using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.Abstractions.Helpers;
using DissertationMeetings.Application.DissertationMeetingDocuments.Models;
using DissertationMeetings.Application.DissertationMeetingDocuments.Queries.GetAll;
using DissertationMeetings.Application.DissertationMeetingDocuments.Queries.GetById;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.DissertationMeetingDocuments;

public class GetAllDissertationMeetingDocumentsRequest
{
    [FromQuery]
    public int Page { get; init; }
    [FromQuery]
    public int PageSize { get; init; }
    [FromQuery]
    public string? SearchTerm { get; init; }
    [FromQuery]
    public Guid? DissertationMeetingId { get; init; }
    [FromQuery]
    public bool IgnoreIrrelevant { get; init; }
}

public sealed class GetAllDissertationMeetingDocumentsEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetAllDissertationMeetingDocumentsRequest>
    .WithActionResult<PagedList<DissertationMeetingDocumentResponse>>
{
    [HttpGet("/dissertation-meeting-documents")]
    [Tags(nameof(DissertationMeetingDocument))]
    public override async Task<ActionResult<PagedList<DissertationMeetingDocumentResponse>>> HandleAsync(
        GetAllDissertationMeetingDocumentsRequest request, 
        CancellationToken cancellationToken = default)
    {
        var query = new GetAllDissertationMeetingDocumentsQuery(
            request.Page,
            request.PageSize,
            request.SearchTerm,
            request.DissertationMeetingId,
            request.IgnoreIrrelevant);

        var result = await mediator.Send(query);

        return Ok(result);
    }
}
