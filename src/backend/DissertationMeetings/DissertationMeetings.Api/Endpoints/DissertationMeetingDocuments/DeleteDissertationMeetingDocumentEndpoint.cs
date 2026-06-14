using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.DissertationMeetingDocuments.Commands.Delete;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.DissertationMeetingDocuments;

public class DeleteDissertationMeetingDocumentRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class DeleteDissertationMeetingDocumentEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<DeleteDissertationMeetingDocumentRequest>
    .WithActionResult
{
    [HttpDelete("/dissertation-meeting-documents/{Id:guid}")]
    [Tags(nameof(DissertationMeetingDocument))]
    public override async Task<ActionResult> HandleAsync(
        DeleteDissertationMeetingDocumentRequest request, 
        CancellationToken cancellationToken = default)
    {
        var command = new DeleteDissertationMeetingDocumentCommand(
            request.Id);

        var result = await mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess ? NoContent() : result.ToProblemDetails();
    }
}
