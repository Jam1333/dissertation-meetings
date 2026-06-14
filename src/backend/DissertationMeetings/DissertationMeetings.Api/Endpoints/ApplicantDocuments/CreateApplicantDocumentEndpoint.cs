using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.ApplicantDocuments.Commands.Create;
using DissertationMeetings.Domain.Entities.Applicants;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ApplicantDocuments;

public record CreateApplicantDocumentRequest(
    string DocumentName, 
    IFormFile File, 
    Guid ApplicantId);

public sealed class CreateApplicantDocumentEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<CreateApplicantDocumentRequest>
    .WithActionResult<Guid>
{
    [HttpPost("/applicant-documents")]
    [Tags(nameof(ApplicantDocument))]
    public override async Task<ActionResult<Guid>> HandleAsync(
        [FromForm] CreateApplicantDocumentRequest request, CancellationToken 
        cancellationToken = default)
    {
        using var fileRequest = request.File.ToFileRequest();

        var command = new CreateApplicantDocumentCommand(
            request.DocumentName,
            fileRequest,
            request.ApplicantId);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
