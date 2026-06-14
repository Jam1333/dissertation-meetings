using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.ApplicantDocuments.Commands.Delete;
using DissertationMeetings.Domain.Entities.Applicants;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ApplicantDocuments;

public class DeleteApplicantDocumentRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class DeleteApplicantDocumentEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<DeleteApplicantDocumentRequest>
    .WithActionResult
{
    [HttpDelete("/applicant-documents/{Id:guid}")]
    [Tags(nameof(ApplicantDocument))]
    public override async Task<ActionResult> HandleAsync(DeleteApplicantDocumentRequest request, CancellationToken cancellationToken = default)
    {
        var command = new DeleteApplicantDocumentCommand(
            request.Id);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? NoContent() : result.ToProblemDetails();
    }
}
