using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.Applicants.Commands.ToggleIrrelevant;
using DissertationMeetings.Domain.Entities.Aspirants;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.Applicants;

public class ToggleApplicantIrrelevantRequest
{
    [FromRoute]
    public Guid Id { get; init; }
}

public sealed class ToggleApplicantIrrelevantEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<ToggleApplicantIrrelevantRequest>
    .WithActionResult
{
    [HttpPut("/applicants/{Id:guid}/toggle-irrelevant")]
    [Tags(nameof(Applicant))]
    public override async Task<ActionResult> HandleAsync(ToggleApplicantIrrelevantRequest request, CancellationToken cancellationToken = default)
    {
        var command = new ToggleApplicantIrrelevantCommand(request.Id);

        var result = await mediator.Send(
            command, 
            cancellationToken);

        return result.IsSuccess ? Ok() : result.ToProblemDetails();
    }
}
