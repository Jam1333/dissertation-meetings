using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.ApplicantDocuments.Models;
using DissertationMeetings.Application.ApplicantDocuments.Queries.GetById;
using DissertationMeetings.Domain.Entities.Applicants;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.ApplicantDocuments;

public class GetApplicantDocumentByIdRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class GetApplicantDocumentByIdEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<GetApplicantDocumentByIdRequest>
    .WithActionResult<ApplicantDocumentResponse>
{
    [HttpGet("/applicant-documents/{Id:guid}")]
    [Tags(nameof(ApplicantDocument))]
    public override async Task<ActionResult<ApplicantDocumentResponse>> HandleAsync(GetApplicantDocumentByIdRequest request, CancellationToken cancellationToken = default)
    {
        var query = new GetApplicantDocumentByIdQuery(
            request.Id);

        var result = await mediator.Send(query);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
