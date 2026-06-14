using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.ApplicantDocuments.Queries.GetFileById;
using DissertationMeetings.Domain.Entities.Applicants;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ApplicantDocuments;

public class GetApplicantDocumentFileByIdRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class GetApplicantDocumentFileByIdEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetApplicantDocumentFileByIdRequest>
    .WithActionResult
{
    [HttpGet("/applicant-documents/{Id:guid}/file")]
    [Tags(nameof(ApplicantDocument))]
    public override async Task<ActionResult> HandleAsync(GetApplicantDocumentFileByIdRequest request, CancellationToken cancellationToken = default)
    {
        var query = new GetApplicantDocumentFileByIdQuery(
            request.Id);

        var result = await mediator.Send(query);

        return result.IsSuccess ? result.Value.ToFileContentResult() : result.ToProblemDetails();
    }
}
