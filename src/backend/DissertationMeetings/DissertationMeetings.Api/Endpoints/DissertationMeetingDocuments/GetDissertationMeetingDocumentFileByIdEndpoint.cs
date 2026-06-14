using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.DissertationMeetingDocuments.Queries.GetFileById;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.DissertationMeetingDocuments;

public class GetDissertationMeetingDocumentFileByIdRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class GetDissertationMeetingDocumentFileByIdEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetDissertationMeetingDocumentFileByIdRequest>
    .WithActionResult
{
    [HttpGet("/dissertation-meeting-documents/{Id:guid}/file")]
    [Tags(nameof(DissertationMeetingDocument))]
    public override async Task<ActionResult> HandleAsync(
        GetDissertationMeetingDocumentFileByIdRequest request, 
        CancellationToken cancellationToken = default)
    {
        var query = new GetDissertationMeetingDocumentFileByIdQuery(
            request.Id);

        var result = await mediator.Send(query);

        return result.IsSuccess ? result.Value.ToFileContentResult() : result.ToProblemDetails();
    }
}
