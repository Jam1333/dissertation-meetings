using Ardalis.ApiEndpoints;
using DissertationMeetings.Api.Extensions;
using DissertationMeetings.Application.Applicants.Commands.Create;
using DissertationMeetings.Domain.Entities.Aspirants;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace DissertationMeetings.Api.Endpoints.Applicants;

public record CreateApplicantRequest(
    string Degree,
    Guid ResearcherId);

public sealed class CreateApplicantEndpoint(
    IMediator mediator)
    : EndpointBaseAsync
    .WithRequest<CreateApplicantRequest>
    .WithActionResult<Guid>
{
    [HttpPost("/applicants")]
    [Tags(nameof(Applicant))]
    public override async Task<ActionResult<Guid>> HandleAsync(
        [FromBody] CreateApplicantRequest request, 
        CancellationToken cancellationToken = default)
    {
        var command = new CreateApplicantCommand(
            request.Degree,
            request.ResearcherId);

        var result = await mediator.Send(
            command,
            cancellationToken);

        return result.IsSuccess ? Ok(result.Value) : result.ToProblemDetails();
    }
}
