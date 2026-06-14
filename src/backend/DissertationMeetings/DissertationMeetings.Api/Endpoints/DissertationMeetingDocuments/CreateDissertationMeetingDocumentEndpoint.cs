using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.DissertationMeetingDocuments.Commands.Create;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.DissertationMeetingDocuments;

public record CreateDissertationMeetingDocumentRequest(
    string DocumentName,
    IFormFile File,
    Guid DissertationMeetingId);

public sealed class CreateDissertationMeetingDocumentEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<CreateDissertationMeetingDocumentRequest>
    .WithActionResult<Guid>
{
    [HttpPost("/dissertation-meeting-documents")]
    [Tags(nameof(DissertationMeetingDocument))]
    public override async Task<ActionResult<Guid>> HandleAsync(
        [FromForm] CreateDissertationMeetingDocumentRequest request, 
        CancellationToken cancellationToken = default)
    {
        using var fileRequest = request.File.ToFileRequest();

        var command = new CreateDissertationMeetingDocumentCommand(
            request.DocumentName,
            fileRequest,
            request.DissertationMeetingId);

        var result = await mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
