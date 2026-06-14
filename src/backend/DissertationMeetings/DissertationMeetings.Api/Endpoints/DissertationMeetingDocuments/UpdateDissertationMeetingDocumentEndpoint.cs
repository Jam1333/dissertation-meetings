using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.DissertationMeetingDocuments.Commands.Update;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.DissertationMeetingDocuments;

public record UpdateDissertationMeetingDocumentRequestBody(
    string DocumentName);

public class UpdateDissertationMeetingDocumentRequest
{
    [FromRoute]
    public Guid Id { get; init; }
    [FromBody]
    public UpdateDissertationMeetingDocumentRequestBody Body { get; init; }
}

public sealed class UpdateDissertationMeetingDocumentEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<UpdateDissertationMeetingDocumentRequest>
    .WithActionResult
{
    [HttpPut("/dissertation-meeting-documents/{Id:guid}")]
    [Tags(nameof(DissertationMeetingDocument))]
    public override async Task<ActionResult> HandleAsync(
        UpdateDissertationMeetingDocumentRequest request, 
        CancellationToken cancellationToken = default)
    {
        var command = new UpdateDissertationMeetingDocumentCommand(
            request.Id,
            request.Body.DocumentName);

        var result = await mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
