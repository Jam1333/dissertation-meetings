using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.Applicants.Commands.Delete;
using DissertationMeetings.Domain.Entities.Aspirants;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.Applicants;

public class DeleteApplicantRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class DeleteApplicantEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<DeleteApplicantRequest>
    .WithActionResult
{
    [HttpDelete("/applicants/{Id:guid}")]
    [Tags(nameof(Applicant))]
    public override async Task<ActionResult> HandleAsync(DeleteApplicantRequest request, CancellationToken cancellationToken = default)
    {
        var command = new DeleteApplicantCommand(request.Id);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? NoContent() : result.ToProblemDetails();
    }
}
