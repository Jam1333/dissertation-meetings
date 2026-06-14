using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.ApplicantDocuments.Commands.ToggleIrrelevant;
using DissertationMeetings.Domain.Entities.Applicants;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ApplicantDocuments;

public class ToggleApplicantDocumentIrrelevantRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class ToggleApplicantDocumentIrrelevantEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<ToggleApplicantDocumentIrrelevantRequest>
    .WithActionResult
{
    [HttpPut("/applicant-documents/{Id:guid}/toggle-irrelevant")]
    [Tags(nameof(ApplicantDocument))]
    public override async Task<ActionResult> HandleAsync(ToggleApplicantDocumentIrrelevantRequest request, CancellationToken cancellationToken = default)
    {
        var command = new ToggleApplicantDocumentIrrelevantCommand(
            request.Id);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
