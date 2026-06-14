using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.ApplicantDocuments.Commands.Update;
using DissertationMeetings.Domain.Entities.Applicants;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ApplicantDocuments;

public record UpdateApplicantDocumentRequestBody(
    string DocumentName);

public class UpdateApplicantDocumentRequest
{
    [FromRoute]
    public Guid Id { get; init; }
    [FromBody]
    public UpdateApplicantDocumentRequestBody Body { get; init; }
}

public sealed class UpdateApplicantDocumentEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<UpdateApplicantDocumentRequest>
    .WithActionResult
{
    [HttpPut("/applicant-documents/{Id:guid}")]
    [Tags(nameof(ApplicantDocument))]
    public override async Task<ActionResult> HandleAsync(UpdateApplicantDocumentRequest request, CancellationToken cancellationToken = default)
    {
        var command = new UpdateApplicantDocumentCommand(
            request.Id,
            request.Body.DocumentName);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
