using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.DissertationMeetingDocuments.Commands.ToggleIrrelevant;
using DissertationMeetings.Domain.Entities.DissertationMeetings;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.DissertationMeetingDocuments;

public class ToggleDissertationMeetingDocumentIrrelevantRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class ToggleDissertationMeetingDocumentIrrelevantEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<ToggleDissertationMeetingDocumentIrrelevantRequest>
    .WithActionResult
{
    [HttpPut("/dissertation-meeting-documents/{Id:guid}/toggle-irrelevant")]
    [Tags(nameof(DissertationMeetingDocument))]
    public override async Task<ActionResult> HandleAsync(
        ToggleDissertationMeetingDocumentIrrelevantRequest request, 
        CancellationToken cancellationToken = default)
    {
        var command = new ToggleDissertationMeetingDocumentIrrelevantCommand(
            request.Id);

        var result = await mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
