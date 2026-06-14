using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.DissertationMeetingDocuments.Models;
using DissertationMeetings.Application.DissertationMeetingDocuments.Queries.GetById;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.DissertationMeetingDocuments;

public class GetDissertationMeetingDocumentByIdRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class GetDissertationMeetingDocumentByIdEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetDissertationMeetingDocumentByIdRequest>
    .WithActionResult<DissertationMeetingDocumentResponse>
{
    [HttpGet("/dissertation-meeting-documents/{Id:guid}")]
    [Tags(nameof(DissertationMeetingDocument))]
    public override async Task<ActionResult<DissertationMeetingDocumentResponse>> HandleAsync(
        GetDissertationMeetingDocumentByIdRequest request, 
        CancellationToken cancellationToken = default)
    {
        var query = new GetDissertationMeetingDocumentByIdQuery(
            request.Id);

        var result = await mediator.Send(query);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
